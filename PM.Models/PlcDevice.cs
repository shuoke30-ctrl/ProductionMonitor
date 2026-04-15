namespace PM.Models
{       /// <summary>
        /// PLC的设备信息类，包含PLC的基本属性和状态信息
        /// </summary>
    public class PlcDevice
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsOnline { get; set; } 
        public DateTime LastOnline { get; set; }

    }
}
