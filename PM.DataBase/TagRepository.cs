using MySql.Data.MySqlClient;
using PM.Models;

namespace PM.DataBase
{
    public class TagRepository
    {
        /// <summary>
        /// 查询某台设备的所有标签
        /// </summary>
        public static List<TagConfig> GetTagsByDevice(int deviceId)
        {
            var list = new List<TagConfig>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT * FROM tag_config WHERE device_id=@deviceId", conn);
            cmd.Parameters.AddWithValue("@deviceId", deviceId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TagConfig
                {
                    Id = reader.GetInt32("id"),
                    DeviceId = reader.GetInt32("device_id"),
                    TagName = reader.GetString("tag_name"),
                    Description = reader.IsDBNull(
                        reader.GetOrdinal("description"))
                        ? "" : reader.GetString("description"),
                    DataType = reader.GetString("data_type"),
                    DataLength = reader.GetInt32("data_length"),
                    FormatType = reader.IsDBNull(
                        reader.GetOrdinal("format_type"))
                        ? "" : reader.GetString("format_type"),
                    AsLength = reader.GetInt32("as_length"),
                    AsOffset = reader.GetInt32("as_offset"),
                    AsBitOffset = reader.GetInt32("as_bit_offset"),
                    ScaleValid = reader.GetBoolean("scale_valid"),
                    AsMin = reader.IsDBNull(
                        reader.GetOrdinal("as_min"))
                        ? 0 : reader.GetDouble("as_min"),
                    AsMax = reader.IsDBNull(
                        reader.GetOrdinal("as_max"))
                        ? 0 : reader.GetDouble("as_max"),
                    OsMin = reader.IsDBNull(
                        reader.GetOrdinal("os_min"))
                        ? 0 : reader.GetDouble("os_min"),
                    OsMax = reader.IsDBNull(
                        reader.GetOrdinal("os_max"))
                        ? 0 : reader.GetDouble("os_max"),
                    Unit = reader.IsDBNull(
                        reader.GetOrdinal("unit"))
                        ? "" : reader.GetString("unit"),
                    MinValue = reader.IsDBNull(
                        reader.GetOrdinal("min_value"))
                        ? 0 : reader.GetDouble("min_value"),
                    MaxValue = reader.IsDBNull(
                        reader.GetOrdinal("max_value"))
                        ? 0 : reader.GetDouble("max_value"),
                });
            }
            return list;
        }


        /// <summary>
        /// 新增标签
        /// </summary>
        public static void AddTag(TagConfig tag)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
        INSERT INTO tag_config 
        (device_id, tag_name, description, data_type, data_length,
         format_type, as_length, as_offset, as_bit_offset,
         scale_valid, as_min, as_max, os_min, os_max,
         unit, min_value, max_value)
        VALUES 
        (@deviceId, @tagName, @desc, @dataType, @dataLength,
         @formatType, @asLength, @asOffset, @asBitOffset,
         @scaleValid, @asMin, @asMax, @osMin, @osMax,
         @unit, @min, @max)", conn);

            cmd.Parameters.AddWithValue("@deviceId", tag.DeviceId);
            cmd.Parameters.AddWithValue("@tagName", tag.TagName);
            cmd.Parameters.AddWithValue("@desc", tag.Description);
            cmd.Parameters.AddWithValue("@dataType", tag.DataType);
            cmd.Parameters.AddWithValue("@dataLength", tag.DataLength);
            cmd.Parameters.AddWithValue("@formatType", tag.FormatType);
            cmd.Parameters.AddWithValue("@asLength", tag.AsLength);
            cmd.Parameters.AddWithValue("@asOffset", tag.AsOffset);
            cmd.Parameters.AddWithValue("@asBitOffset", tag.AsBitOffset);
            cmd.Parameters.AddWithValue("@scaleValid", tag.ScaleValid);
            cmd.Parameters.AddWithValue("@asMin", tag.AsMin);
            cmd.Parameters.AddWithValue("@asMax", tag.AsMax);
            cmd.Parameters.AddWithValue("@osMin", tag.OsMin);
            cmd.Parameters.AddWithValue("@osMax", tag.OsMax);
            cmd.Parameters.AddWithValue("@unit", tag.Unit);
            cmd.Parameters.AddWithValue("@min", tag.MinValue);
            cmd.Parameters.AddWithValue("@max", tag.MaxValue);

            cmd.ExecuteNonQuery();
        }


        /// <summary>
        /// 保存历史数据
        /// </summary>
        public static void SaveHistory(TagValue tagValue)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                INSERT INTO tag_history (tag_id, value, timestamp)
                VALUES (@tagId, @value, @time)", conn);
            cmd.Parameters.AddWithValue("@tagId", tagValue.TagId);
            cmd.Parameters.AddWithValue("@value", tagValue.Value);
            cmd.Parameters.AddWithValue("@time", tagValue.Timestamp);
            cmd.ExecuteNonQuery();
        }
    }
}