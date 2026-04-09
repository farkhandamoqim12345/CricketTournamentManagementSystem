using System;
using System.Data;
using System.Data.SqlClient;

namespace CricketTournamentManagementSystem.Database
{
    public class DbHelper
    {
        public string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CricketDB;Integrated Security=True;";

        public void ExecuteQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        // Login check — role bhi return karta hai
        public (bool success, string role, string fullName, int userId) CheckLogin(
            string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT UserId, Role, FullName FROM Users 
                                 WHERE Username=@u AND Password=@p";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            return (true,
                                    r["Role"].ToString()!,
                                    r["FullName"].ToString()!,
                                    Convert.ToInt32(r["UserId"]));
                    }
                }
            }
            return (false, "", "", 0);
        }
    }
}