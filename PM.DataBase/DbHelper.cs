using MySql.Data.MySqlClient;

namespace PM.DataBase
{
    /// <summary>
    /// 数据库连接助手
    /// </summary>
    public class DbHelper
    {
        // 数据库连接字符串，后面改成你自己的IP和密码
        private static string _connStr =
            "Server=localhost;Database=productiondb;Uid=root;Pwd=123456;";

        /// <summary>
        /// 获取数据库连接
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connStr);
        }

        /// <summary>
        /// 测试数据库连接是否正常
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
