using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace LibraryManagementAPI.Repositories
{
    public class ValidateUserRepository : IValidateUser
    {
        private readonly string _connectionString;

        public ValidateUserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public string ValidateUser(string username, string password)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("ValidateUser", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;
            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 500).Value = password;

            SqlParameter outParam = new SqlParameter("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outParam);

            con.Open();
            cmd.ExecuteNonQuery();

            string output = outParam.Value?.ToString();

            
            if (string.IsNullOrWhiteSpace(output))
                output = "500 - Internal server error";

            return output;
        }

    }
}
