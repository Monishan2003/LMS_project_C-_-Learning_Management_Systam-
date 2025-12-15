using MySql.Data.MySqlClient;
using System.Configuration;

namespace UniSphereLMS.Database
{
    public static class DbConnection
    {
        /// <summary>
        /// Creates a new MySQL connection using the "LMSDB" connection string.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["LMSDB"].ConnectionString;
            return new MySqlConnection(connStr);
        }
    }
}
