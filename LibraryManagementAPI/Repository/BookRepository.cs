using LibraryManagementAPI.Interface;
using LibraryManagementAPI.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace LibraryManagementAPI.Repository
{
    public class BookRepository : IBook
    {
        private readonly string _connection;

        public BookRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

        
        public IEnumerable<BookModel> GetAvailableBooks()
        {
            List<BookModel> books = new();

            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new(@"
                        SELECT BookUid, Title
                        FROM Books
                        WHERE Status = 1
    ", con);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                books.Add(new BookModel
                {
                    BookUid = Convert.ToInt32(dr["BookUid"]),
                    Title = dr["Title"].ToString()
                });
            }

            return books;
        }

        
        public IEnumerable<BookModel> GetAllBook()
        {
            List<BookModel> books = new();

            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("GetAllBooks", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                books.Add(new BookModel
                {
                    BookUid = Convert.ToInt32(dr["BookUid"]),
                    Title = dr["Title"].ToString(),
                    Author = dr["Author"].ToString(),
                    ISBN = dr["ISBN"].ToString(),
                    PublishedYear = Convert.ToInt32(dr["PublishedYear"]),
                    Quantity = Convert.ToInt32(dr["Quantity"]),
                    AvailableCopies = Convert.ToInt32(dr["AvailableCopies"]),
                });
            }

            return books;
        }

        
        public BookModel GetBookById(int id)
        {
            BookModel book = null;

            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("GetBookById", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@BookUid", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                book = new BookModel
                {
                    BookUid = Convert.ToInt32(dr["BookUid"]),
                    Title = dr["Title"].ToString(),
                    Author = dr["Author"].ToString(),
                    ISBN = dr["ISBN"].ToString(),
                    PublishedYear = Convert.ToInt32(dr["PublishedYear"]),
                    Quantity = Convert.ToInt32(dr["Quantity"]),
                    AvailableCopies = Convert.ToInt32(dr["AvailableCopies"]),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    CreatedBy = dr["CreatedBy"].ToString()
                };
            }

            return book;
        }

        
        public string CreateBook(BookModel model)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("CreateBook", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Title", model.Title);
            cmd.Parameters.AddWithValue("@Author", model.Author);
            cmd.Parameters.AddWithValue("@ISBN", model.ISBN);
            cmd.Parameters.AddWithValue("@PublishedYear", model.PublishedYear);
            cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
            cmd.Parameters.AddWithValue("@AvailableCopies", model.AvailableCopies);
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

        
        public string UpdateBook(BookModel model)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("UpdateBook", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@BookUid", model.BookUid);
            cmd.Parameters.AddWithValue("@Title", model.Title);
            cmd.Parameters.AddWithValue("@Author", model.Author);
            cmd.Parameters.AddWithValue("@ISBN", model.ISBN);
            cmd.Parameters.AddWithValue("@PublishedYear", model.PublishedYear);
            cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
            cmd.Parameters.AddWithValue("@AvailableCopies", model.AvailableCopies);

            SqlParameter msg = new("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(msg);

            con.Open();
            cmd.ExecuteNonQuery();

            return msg.Value.ToString();
        }

        
        public string DeleteBook(int id)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("DeleteBook", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@BookUid", id);

            SqlParameter outMsg = new("@OutMsg", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outMsg);

            con.Open();
            cmd.ExecuteNonQuery();

            return outMsg.Value?.ToString() ?? "500 - No response from database";
        }
    }
}
