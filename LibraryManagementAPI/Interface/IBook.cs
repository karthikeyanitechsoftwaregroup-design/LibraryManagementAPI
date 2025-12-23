using LibraryManagementAPI.Model;

namespace LibraryManagementAPI.Interface
{
    public interface IBook
    {
        IEnumerable<BookModel> GetAllBook();
        BookModel GetBookById(int id);
        IEnumerable<BookModel> GetAvailableBooks();

        string CreateBook(BookModel model);
        string UpdateBook(BookModel model);
        string DeleteBook(int id);
    }
}
