using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface IBookRepository
    {
        List<Book> GetAllBooks();

        int AddBookDAO(Book Book);

        int UpdateBookDAO(Book Book);
    }
}
