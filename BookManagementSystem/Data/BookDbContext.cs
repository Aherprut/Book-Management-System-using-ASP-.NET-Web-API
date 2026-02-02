using BookManagementSystem.Model;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        {

        }
        public DbSet<Book> TBLBOOK { get; set; }
    }
}
