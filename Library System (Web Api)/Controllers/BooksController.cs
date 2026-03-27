using Library_System__Web_Api_.Data;
using Library_System__Web_Api_.Dtos;
using Library_System__Web_Api_.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_System__Web_Api_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public BooksController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var book = await _dbContext.Books.ToListAsync();
            return Ok(book);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Getbook(int id)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }
        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBooksRequest bookRequest)
        {
            if (bookRequest is not null)
            {
                if (string.IsNullOrEmpty(bookRequest.Title))
                    return BadRequest(" Title is required.");
                if (bookRequest.ISBN == default)
                    return BadRequest("ISBN is required.");

                var book = new Book
                {
                    Title = bookRequest.Title,
                    ISBN = bookRequest.ISBN,
                    AuthorId = bookRequest.AuthorId
                };
                await _dbContext.Books.AddAsync(book);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid book data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBook(UpdateBooksRequest bookRequest)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == bookRequest.Id);
            if (book == null)
                return NotFound();
            book.Title = bookRequest.Title;
            book.ISBN = bookRequest.ISBN;
            book.AuthorId = bookRequest.AuthorId;
            _dbContext.Books.Update(book);
            await _dbContext.SaveChangesAsync();
            return Ok(book);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
                return NotFound();
            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
            return Ok(book);
        }
    }
}
