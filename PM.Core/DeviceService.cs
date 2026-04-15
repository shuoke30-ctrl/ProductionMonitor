using PM.DataBase;
using PM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PM.Core
{
    public class DeviceService : IDisposable
    {
        private readonly DeviceServiceConfig _config;
        private PlcConnector? _connector;
        private CancellationTokenSource? _cts;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private bool _disposed;

        // UI线程同步上下文（解决界面刷新问题）
        private readonly SynchronizationContext? _uiContext;

        // 事件定义
        public event Action<List<PlcDevice>>? OnDevicesRefreshed;
        public event Action<int, bool>? OnDeviceStatusChanged;
        public event Action<string>? OnError;
        public event Action<string>? OnLog;

        private List<PlcDevice> _devices = new();
        private Dictionary<int, List<TagConfig>> _tagMap = new();
        private int _currentDeviceId = -1;

        public int CurrentDeviceId => _currentDeviceId;

        public DeviceService(DeviceServiceConfig? config = null)
        {
            _config = config ?? new DeviceServiceConfig();
            _uiContext = SynchronizationContext.Current;   // 在UI线程创建时捕获
        }

        private void PostToUI(Action action)
        {
            if (_uiContext != null)
                _uiContext.Post(_ => action(), null);
            else
                action();
        }

        public List<PlcDevice> Initialize()
        {
            try
            {
                _devices = PlcDeviceRepository.GetAllDevices();
                _tagMap.Clear();
                foreach (var d in _devices)
                    _tagMap[d.Id] = TagRepository.GetTagsByDevice(d.Id);

                OnLog?.Invoke($"初始化完成，共{_devices.Count}台设备");
                return _devices;
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"初始化失败：{ex.Message}");
                return new List<PlcDevice>();
            }
        }

        public List<PlcDevice> Refresh()
        {
            var devices = Initialize();
            OnDevicesRefreshed?.Invoke(devices);
            return devices;
        }

        /// <summary>
        /// 连接单台设备，自动断线重连
        /// </summary>
        public async Task ConnectDeviceAsync(
            int deviceId,
            Action<bool> onStatusChanged,
            Action<List<TagValue>> onDataReceived)
        {
            if (!await _lock.WaitAsync(300))
            {
                OnLog?.Invoke("操作太频繁，请稍候");
                return;
            }

            try
            {
                await StopConnectorAsync();

                _currentDeviceId = deviceId;
                var device = _devices.FirstOrDefault(d => d.Id == deviceId);
                if (device == null) return;

                var tags = _tagMap.GetValueOrDefault(deviceId) ?? new List<TagConfig>();

                _cts = new CancellationTokenSource();
                _connector = new PlcConnector(device, _config);

                // 订阅事件，使用 PostToUI 保证在UI线程执行
                _connector.OnConnectionChanged += ok =>
                {
                    PostToUI(() =>
                    {
                        OnDeviceStatusChanged?.Invoke(deviceId, ok);
                        onStatusChanged(ok);
                    });
                };

                _connector.OnDataReceived += values =>
                {
                    PostToUI(() => onDataReceived(values));
                };

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _connector.StartAsync(tags, _cts.Token);
                    }
                    catch (OperationCanceledException) { }
                    catch (Exception ex)
                    {
                        PostToUI(() => OnError?.Invoke($"设备{deviceId}：{ex.Message}"));
                    }
                });
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task StopConnectorAsync()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                await Task.Delay(_config.StopWaitMs);
                _cts.Dispose();
                _cts = null;
            }
            _connector?.Stop();
            _connector?.Dispose();
            _connector = null;
        }

        public List<TagConfig> GetTags(int deviceId) =>
            _tagMap.GetValueOrDefault(deviceId) ?? new List<TagConfig>();

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _cts?.Cancel();
            _cts?.Dispose();
            _connector?.Stop();
            _connector?.Dispose();

            OnDevicesRefreshed = null;
            OnDeviceStatusChanged = null;
            OnError = null;
            OnLog = null;

            try { _lock.Dispose(); } catch { }
        }
    }
}