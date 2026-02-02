using BookManagementSystem.Data;
using BookManagementSystem.Model;
using BookManagementSystem.Repository.Definition;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Data;
using System.Data.SqlClient;

namespace BookManagementSystem.Repository.Implementation
{
    public class BookRepository : IBookRepository
    {
        public readonly BookDbContext  db; //use to connect with database
        public BookRepository(BookDbContext db)
        {
            this.db = db;
        }
        
        public async Task<Book> AddBookAsync(Book book)
        {
            try
            {
                Book exist = await this.db.TBLBOOK.FirstOrDefaultAsync(ob => ob.Name ==book.Name);
                if(exist != null)
                {
                    Console.WriteLine("Book already exists");
                    //return null;
                }
                EntityEntry<Book> b1 = await this.db.TBLBOOK.AddAsync(book);
                await this.db.SaveChangesAsync();//Database मध्ये changes permanently save करतो.
                return b1.Entity;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            bool isDeleted = false;
            Book exist = await this.db.TBLBOOK.FirstOrDefaultAsync(ob => ob.Id == id);
            if(exist != null)
            {
                this.db.TBLBOOK.Remove(exist);
                isDeleted = await this.db.SaveChangesAsync() > 0;
            }
            return isDeleted;
        }

        public async Task<IList<Book>> GetAllBookAsync()
        {
            var res = await this.db.TBLBOOK.ToListAsync();
            return res;
        }

        public async Task<Book> UpdateBookAsync(int id, Book book)
        {
            Book exist = await this.db.TBLBOOK.FirstOrDefaultAsync(ob => ob.Id == id);
            if(exist != null )
            {
                exist.Name = book.Name;
                exist.Author = book.Author;
                exist.Price = book.Price;

                this.db.TBLBOOK.Update(exist);
                await this.db.SaveChangesAsync();
            }
             return exist;


        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await db.TBLBOOK.FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}


