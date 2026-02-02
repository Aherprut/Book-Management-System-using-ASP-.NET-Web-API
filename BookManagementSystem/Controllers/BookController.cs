using BookManagementSystem.DTO;
using BookManagementSystem.Helper;
using BookManagementSystem.Model;
using BookManagementSystem.Repository.Definition;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BookManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository repo;

        public BookController(IBookRepository repo)
        {
            this.repo = repo;
        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook([FromBody] Book book)
        {
            Book result = await repo.AddBookAsync(book);

            return result == null
                ? BadRequest(ApiResponse<string>.Failure("Book already exists"))
                : Ok(ApiResponse<Book>.Success("Book Added Successfully", result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            IList<Book> books = await repo.GetAllBookAsync();

            return books.Count > 0
                ? Ok(ApiResponse<IList<Book>>.Success("Data Fetch", books))
                : NotFound(ApiResponse<string>.Failure("Data Not Found"));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            Book book = await repo.GetBookByIdAsync(id);

            return book != null
                ? Ok(ApiResponse<Book>.Success("Data Fetch", book))
                : NotFound(ApiResponse<string>.Failure("Data Not Found"));
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookDTO b)
        {
            Book update = new Book
            {
                Name = b.Name,
                Author = b.Author,
                Price = b.Price
            };

            Book res = await repo.UpdateBookAsync(id, update);

            return res != null
                ? Ok(ApiResponse<Book>.Success("Book Updated Successfully", res))
                : BadRequest(ApiResponse<string>.Failure("Book Not Found"));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            bool isDeleted = await repo.DeleteBookAsync(id);

            return isDeleted
                ? Ok(ApiResponse<int>.Success("Book Deleted Successfully", id))
                : BadRequest(ApiResponse<string>.Failure("Book Not Found"));
        }
    }

}
