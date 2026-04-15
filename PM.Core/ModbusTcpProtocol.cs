using NModbus;
using System.Net.Sockets;

namespace PM.Core
{
    public class ModbusTcpProtocol : IProtocol
    {
        private readonly string _ip;
        private readonly int _port;
        private readonly byte _slaveId;
        private readonly int _connectTimeoutMs;
        private readonly int _readTimeoutMs;
        private TcpClient? _client;
        private IModbusMaster? _master;
        private readonly object _lock = new();
        private bool _disposed;

        public bool IsConnected { get; private set; }

        public ModbusTcpProtocol(string ip, int port = 502,
            int slaveId = 1, int connectTimeoutMs = 3000,
            int readTimeoutMs = 1000)
        {
            _ip = ip;
            _port = port;
            _slaveId = (byte)slaveId;
            _connectTimeoutMs = connectTimeoutMs;
            _readTimeoutMs = readTimeoutMs;
        }

        public bool Connect()
        {
            lock (_lock)
            {
                if (_disposed) return false;
                CleanUp();
                try
                {
                    _client = new TcpClient();
                    _client.Client.SetSocketOption(
                        SocketOptionLevel.Socket,
                        SocketOptionName.KeepAlive, true);
                    var ka = new byte[12];
                    BitConverter.GetBytes(1).CopyTo(ka, 0);
                    BitConverter.GetBytes(2000).CopyTo(ka, 4);
                    BitConverter.GetBytes(1000).CopyTo(ka, 8);
                    _client.Client.IOControl(
                        IOControlCode.KeepAliveValues, ka, null);

                    if (!_client.ConnectAsync(_ip, _port)
                        .Wait(_connectTimeoutMs))
                    {
                        CleanUp();
                        return false;
                    }

                    var factory = new ModbusFactory();
                    _master = factory.CreateMaster(_client);
                    _master.Transport.ReadTimeout = _readTimeoutMs;
                    _master.Transport.WriteTimeout = _readTimeoutMs;
                    IsConnected = true;
                    return true;
                }
                catch
                {
                    CleanUp();
                    return false;
                }
            }
        }

        public void Disconnect()
        {
            lock (_lock) { CleanUp(); }
        }

        public byte[] ReadData(int startAddress, int length)
        {
            lock (_lock)
            {
                if (_master == null || !IsConnected)
                    throw new InvalidOperationException("未连接");
                try
                {
                    var regs = _master.ReadHoldingRegisters(
                        _slaveId, (ushort)startAddress,
                        (ushort)length);
                    return ToBytes(regs, length);
                }
                catch
                {
                    IsConnected = false;
                    throw;
                }
            }
        }

        // reg[0]=低Word reg[1]=高Word 小端
        private static byte[] ToBytes(ushort[] regs, int length)
        {
            if (length == 1)
                return new byte[]
                {
                    (byte)(regs[0] & 0xFF),
                    (byte)(regs[0] >> 8)
                };

            if (length == 2)
                return new byte[]
                {
                    (byte)(regs[0] & 0xFF),
                    (byte)(regs[0] >> 8),
                    (byte)(regs[1] & 0xFF),
                    (byte)(regs[1] >> 8)
                };

            var bytes = new byte[regs.Length * 2];
            for (int i = 0; i < regs.Length; i++)
            {
                bytes[i * 2] = (byte)(regs[i] & 0xFF);
                bytes[i * 2 + 1] = (byte)(regs[i] >> 8);
            }
            return bytes;
        }

        public bool WriteData(int address, byte[] data)
        {
            lock (_lock)
            {
                if (_master == null || !IsConnected)
                    return false;
                try
                {
                    ushort val = (ushort)(data[0] | (data[1] << 8));
                    _master.WriteSingleRegister(
                        _slaveId, (ushort)address, val);
                    return true;
                }
                catch
                {
                    IsConnected = false;
                    return false;
                }
            }
        }

        private void CleanUp()
        {
            try { _master?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            _master = null;
            _client = null;
            IsConnected = false;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            lock (_lock) { CleanUp(); }
        }
    }
}
