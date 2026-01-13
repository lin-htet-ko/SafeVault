using System;
using System.Data;
using System.Data.SqlClient;

public class UserRepository
{
    private readonly string _connectionString = "";

    public DataTable GetUserByCredentials(string username, string password)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            string query = "SELECT UserId, Username, Email FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Add parameters safely
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 256).Value = password;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable result = new DataTable();
                adapter.Fill(result);

                return result;
            }
        }
    }
}
