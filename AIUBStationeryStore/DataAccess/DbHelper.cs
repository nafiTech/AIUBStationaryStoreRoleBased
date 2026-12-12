using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AIUBStationeryStore.DataAccess
{
    /// <summary>
    /// Shared helpers for talking to SQL Server.
    /// The connection string "connString" is read from App.config.
    /// </summary>
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["connString"].ConnectionString; }
        }

        
        public static SqlParameter P(string name, SqlDbType type, object value, int size = 0)
        {
            SqlParameter p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
