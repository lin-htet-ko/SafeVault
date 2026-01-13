using System;
using System.Data.SqlClient;
using BCrypt.Net;
using Microsoft.AspNetCore.Identity;

public class AuthService
{
    private readonly string _connectionString = "";

    public AuthService(IConfiguration  config)
    {
        _connectionString = config.GetConnectionString("SafeVaultConnection");
    }
    

    /// Verifies login credentials using bcrypt password hashing.
    public User? Login(string username, string password)
    {
        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();

            string query = "SELECT * FROM Users WHERE Username = @Username";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                using(var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string dbEmail = reader["Email"].ToString();
                        string dbPasswordHash = reader["Password"].ToString();
                        string dbRole = reader["Role"].ToString();

                        // Verify password against stored bcrypt hash
                        var result = BCrypt.Net.BCrypt.Verify(password, dbPasswordHash);
                        if(result)
                        {
                            return new User
                            {
                                Email = dbEmail,
                                Password = dbPasswordHash,
                                Role = dbRole
                            };
                        }
                        else return null;
                    }
                    else return null;
                }
            }
        }
    }

    /// Registers a new user with bcrypt-hashed password.
    public void Register(string email, string password, string role)
    {
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        using (SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();

            string query = "INSERT INTO Users (Email, PasswordHash) VALUES (@Email, @PasswordHash, @Role)";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Role", role);

                cmd.ExecuteNonQuery();
            }
        }
    }

    public async Task AssignRole(UserManager<IdentityRole> userManager, string username, string role) {
        var user = await userManager.FindByNameAsync(username);
        if (user != null)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
