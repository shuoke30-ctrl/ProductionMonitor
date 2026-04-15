using PM.Models;

namespace PM.Core
{
    public class PlcConnector : IDisposable
    {
        private readonly PlcDevice _device;
        private readonly DeviceServiceConfig _config;
        private readonly IProtocol _protocol;
        private CancellationTokenSource? _cts;
        private bool _disposed;

        public event Action<List<TagValue>>? OnDataReceived;
        public event Action<bool>? OnConnectionChanged;
        public bool IsConnected => _protocol.IsConnected;

        public PlcConnector(PlcDevice device,
            DeviceServiceConfig? config = null)
        {
            _device = device;
            _config = config ?? new DeviceServiceConfig();
            _protocol = new ModbusTcpProtocol(
                device.IpAddress, device.Port,
                _config.SlaveId,
                _config.ConnectTimeoutMs,
                _config.ReadTimeoutMs);
        }

        public async Task StartAsync(List<TagConfig> tags,
            CancellationToken external = default)
        {
            _cts = CancellationTokenSource
                .CreateLinkedTokenSource(external);
            await RunLoopAsync(tags, _cts.Token);
        }

        public void Stop()
        {
            _cts?.Cancel();
            _protocol.Disconnect();
        }

        private async Task RunLoopAsync(
            List<TagConfig> tags, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (!_protocol.IsConnected)
                {
                    bool ok = false;
                    try { ok = _protocol.Connect(); } catch { }
                    OnConnectionChanged?.Invoke(ok);
                    if (!ok)
                    {
                        try
                        {
                            await Task.Delay(
                                _config.ReconnectIntervalMs, token);
                        }
                        catch (OperationCanceledException) { break; }
                        continue;
                    }
                }

                try
                {
                    var values = ReadTags(tags);
                    OnDataReceived?.Invoke(values);
                    await Task.Delay(1000, token);
                }
                catch (OperationCanceledException) { break; }
                catch
                {
                    _protocol.Disconnect();
                    OnConnectionChanged?.Invoke(false);
                    try { await Task.Delay(100, token); }
                    catch { break; }
                }
            }
        }

        private List<TagValue> ReadTags(List<TagConfig> tags)
        {
            var values = new List<TagValue>();
            foreach (var tag in tags)
            {
                double raw = 0;
                try
                {
                    int addr = tag.AsOffset / 2 + 1;
                    int count = Math.Max(1, tag.DataLength / 2);
                    var bytes = _protocol.ReadData(addr, count);
                    raw = ParseValue(bytes, tag.FormatType,
                        tag.DataLength);
                }
                catch { }

                double eng = Math.Round(tag.ConvertValue(raw), 2);
                values.Add(new TagValue
                {
                    TagId = tag.Id,
                    TagName = tag.TagName,
                    Value = eng,
                    IsAlarm = tag.MinValue != tag.MaxValue &&
                        (eng < tag.MinValue || eng > tag.MaxValue),
                    Timestamp = DateTime.Now
                });
            }
            return values;
        }

        private static double ParseValue(byte[] bytes,
            string formatType, int dataLength)
        {
            if (dataLength <= 2)
                return BitConverter.ToUInt16(bytes, 0);
            if (formatType.Contains("Dword"))
                return BitConverter.ToUInt32(bytes, 0);
            if (formatType == "FloatToFloat")
                return BitConverter.ToSingle(bytes, 0);
            if (formatType == "FloatToUnsignedWord")
                return BitConverter.ToUInt16(bytes, 0);
            return BitConverter.ToUInt32(bytes, 0);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Stop();
            _protocol.Dispose();
        }
    }
}
