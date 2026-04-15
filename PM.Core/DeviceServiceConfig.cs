using System;
using System.Collections.Generic;
using System.Text;

namespace PM.Core
{
    public class DeviceServiceConfig
    {
        public int ConnectTimeoutMs { get; set; } = 3000;
        public int ReadTimeoutMs { get; set; } = 1000;
        public int ReconnectIntervalMs { get; set; } = 5000;
        public int StopWaitMs { get; set; } = 200;
        public int SlaveId { get; set; } = 1;
    }
}

