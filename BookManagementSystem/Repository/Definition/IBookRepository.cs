using BookManagementSystem.Model;

namespace BookManagementSystem.Repository.Definition
{
    public interface IBookRepository
    {
        
        Task<IList<Book>> GetAllBookAsync();
        Task<Book> AddBookAsync(Book book);
        Task<Book> UpdateBookAsync(int id,Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<Book> GetBookByIdAsync(int bookId);
        
    }
}
