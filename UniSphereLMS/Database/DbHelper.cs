using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace UniSphereLMS.Database
{
    public static class DbHelper
    {
        private static MySqlConnection GetConnection() => DbConnection.GetConnection();

        // SELECT → DataTable
        public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            var dt = new DataTable();

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new MySqlDataAdapter(cmd)) // Fixed typo here
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        // INSERT / UPDATE / DELETE → affected rows
        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Single value (Scalar)
        public static object ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
