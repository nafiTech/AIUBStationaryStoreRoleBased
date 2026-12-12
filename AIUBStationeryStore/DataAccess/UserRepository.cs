using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AIUBStationeryStore.Models;

namespace AIUBStationeryStore.DataAccess
{
    public static class UserRepository
    {
        
        public static User GetByUsername(string username)
        {
            const string sql =
                "SELECT UserId, FullName, Phone, Username, PasswordHash, Role, CreatedAt " +
                "FROM tbl_users WHERE Username = @Username";

            DataTable dt = DbHelper.GetTable(sql,
                DbHelper.P("@Username", SqlDbType.NVarChar, username, 100));

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new User
            {
                UserId = Convert.ToInt32(r["UserId"]),
                FullName = r["FullName"].ToString(),
                Phone = r["Phone"].ToString(),
                Username = r["Username"].ToString(),
                PasswordHash = r["PasswordHash"].ToString(),
                Role = r["Role"].ToString(),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }

        
        public static void Insert(User u)
        {
            const string sql =
                "INSERT INTO tbl_users (FullName, Phone, Username, PasswordHash, Role) " +
                "VALUES (@FullName, @Phone, @Username, @PasswordHash, @Role)";

            DbHelper.Execute(sql,
                DbHelper.P("@FullName", SqlDbType.NVarChar, u.FullName, 100),
                DbHelper.P("@Phone", SqlDbType.NVarChar, u.Phone, 20),
                DbHelper.P("@Username", SqlDbType.NVarChar, u.Username, 30),
                DbHelper.P("@PasswordHash", SqlDbType.NVarChar, u.PasswordHash, 255),
                DbHelper.P("@Role", SqlDbType.NVarChar, u.Role, 10));
        }
    }
}
