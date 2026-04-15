using MySql.Data.MySqlClient;
using PM.Models;

namespace PM.DataBase
{
    public class PlcDeviceRepository
    {
        /// <summary>
        /// 查询所有设备
        /// </summary>
        public static List<PlcDevice> GetAllDevices()
        {
            var list = new List<PlcDevice>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT * FROM plc_devices WHERE is_active=1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PlcDevice
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    IpAddress = reader.GetString("ip_address"),
                    Port = reader.GetInt32("port"),
                    Location = reader.GetString("location"),
                    IsActive = reader.GetInt32("is_active") == 1
                });
            }
            return list;
        }

        /// <summary>
        /// 新增设备
        /// </summary>
        public static void AddDevice(PlcDevice device)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                INSERT INTO plc_devices 
                (name, ip_address, port, location, is_active)
                VALUES (@name, @ip, @port, @location, 1)", conn);
            cmd.Parameters.AddWithValue("@name", device.Name);
            cmd.Parameters.AddWithValue("@ip", device.IpAddress);
            cmd.Parameters.AddWithValue("@port", device.Port);
            cmd.Parameters.AddWithValue("@location", device.Location);
            cmd.ExecuteNonQuery();
        }
    }
}
