using PM.Models;

namespace PM.Core
{
    public interface IProtocol : IDisposable
    {
        bool IsConnected { get; }
        bool Connect();
        void Disconnect();
        byte[] ReadData(int startAddress, int length);
        bool WriteData(int address, byte[] data);
    }
}
