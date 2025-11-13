using Luvra.IServices;
using Luvra.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;

namespace Luvra.Services
{
    public class SignUp : ISignUp
    {
        private readonly IConfiguration _configuration;

        public SignUp(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string SendOtpToUser(SignUpDetails signUp)
        {
            var userExistence = CheckUser(signUp.username, signUp.email);
            if (userExistence)
            {
                return "Username or Email already exists";
            }

            return "OTP sent successfully";
        }
        public string CreateUser(SignUpDetails signUp)
        {
            
            byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(signUp.password);

            var query = GetEmbeddedQuery.GetSql("CreateUser.sql");
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", signUp.Name);
                    command.Parameters.AddWithValue("@Email", signUp.email);
                    command.Parameters.AddWithValue("@Username", signUp.username);
                    command.Parameters.AddWithValue("@Password", passwordBytes);
                    command.ExecuteNonQuery();
                }
            }
            return "User created successfully";
        }

        public Boolean CheckUser(string username, string email)
        {
            var query = GetEmbeddedQuery.GetSql("CheckUser.sql");
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using ( SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Email", email);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            return true;
                        }
                    }

                }

            }
            return false;
        }
    }
}
