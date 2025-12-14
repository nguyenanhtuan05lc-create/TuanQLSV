using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TuanQLSV.Back_end.Data;

namespace TuanQLSV.Back_end.URepo;
    public class UserRepo
    {
        public string ValidateLogin(string username = "", string password = "")
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open(); // Mở kết nối
                string sql = @"Select Role from Users where ";
                sql += @"UserName = @username and PasswordHash = @password and TrangThai = 1";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", hashPassword(password));

                    object result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
        public static string hashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                //làm cái gì đó để mã hóa và giải mã ở đây
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public bool updateUserPassword(string password)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open(); // Mở kết nối
                string sql = "update Users set passwordHash = @password";
                using (SqlCommand sqlCommand = new SqlCommand(sql, conn))
                {
                    sqlCommand.Parameters.AddWithValue("@password", hashPassword(password));
                    sqlCommand.ExecuteNonQuery();
                    return true;
                }
            }

        }
    }
