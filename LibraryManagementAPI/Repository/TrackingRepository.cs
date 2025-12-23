using LibraryManagementAPI.Interface;
using LibraryManagementAPI.Model;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagementAPI.Repository
{
    public class TrackingRepository : ITracking
    {
        private readonly string _connection;

        public TrackingRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

        public IEnumerable<TrackingModelById> GetAllTracking()
        {
            List<TrackingModelById> list = new();

            using SqlConnection con = new(_connection);
            SqlCommand cmd = new("GetAllTracking", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new TrackingModelById
                {
                    TrackingUid = Convert.ToInt32(dr["TrackingUid"]),
                    BookUid = Convert.ToInt32(dr["BookUid"]),
                    Title = dr["Title"].ToString(),
                    FirstName = dr["FirstName"].ToString(),
                    LastName = dr["LastName"].ToString(),
                    Email = dr["Email"].ToString(),
                    Phone = dr["Phone"].ToString(),

                    
                    TrackingStatus = dr["TrackingStatus"].ToString(),

                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    CreatedBy = dr["CreatedBy"].ToString()
                });
            }

            return list;
        }


        public TrackingModelById GetTrackingById(int id)
        {
            TrackingModelById model = null;

            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("GetTrackingById", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            
            cmd.Parameters.AddWithValue("@TrackingUid", id);

            
            SqlParameter outMsgParam = new SqlParameter("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outMsgParam);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model = new TrackingModelById
                {
                    TrackingUid = Convert.ToInt32(dr["TrackingUid"]),
                    BookUid = Convert.ToInt32(dr["BookUid"]),
                    Title = dr["Title"].ToString(),
                    FirstName = dr["FirstName"].ToString(),
                    LastName = dr["LastName"].ToString(),
                    Email = dr["Email"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    TrackingStatus = dr["TrackingStatus"].ToString(),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    CreatedBy = dr["CreatedBy"].ToString()
                };
            }

            dr.Close();

            
            string outMsg = outMsgParam.Value?.ToString();
            return model;
        }


        public string CreateTracking(TrackingModel model)
        {
            using SqlConnection con = new(_connection);
            SqlCommand cmd = new("CreateTracking", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@BookUid", model.BookUid);
            cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
            cmd.Parameters.AddWithValue("@LastName", model.LastName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Phone", model.Phone);
            cmd.Parameters.AddWithValue("@TrackingStatus", model.TrackingStatus);
            cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy ?? "System");

            SqlParameter msg = new("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(msg);

            con.Open();
            cmd.ExecuteNonQuery();
            return msg.Value.ToString();
        }

        public string UpdateTracking(TrackingModel model)
        {
            using SqlConnection con = new(_connection);
            SqlCommand cmd = new("UpdateTracking", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TrackingUid", model.TrackingUid);
            cmd.Parameters.AddWithValue("@BookUid", model.BookUid);
            cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
            cmd.Parameters.AddWithValue("@LastName", model.LastName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Phone", model.Phone);
            cmd.Parameters.AddWithValue("@TrackingStatus", model.TrackingStatus);

            SqlParameter msg = new("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(msg);

            con.Open();
            cmd.ExecuteNonQuery();
            return msg.Value.ToString();
        }

        public string DeleteTracking(int id)
        {
            using SqlConnection con = new(_connection);
            SqlCommand cmd = new("DeleteTracking", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TrackingUid", id);

            SqlParameter msg = new("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(msg);

            con.Open();
            cmd.ExecuteNonQuery();
            return msg.Value.ToString();
        }
    }
}
