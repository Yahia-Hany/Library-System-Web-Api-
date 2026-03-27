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
    public class AuthorsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public AuthorsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            var author = await _dbContext.Authors.ToListAsync();
            return Ok(author);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Getauthor(int id)
        {
            var author = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (author == null)
                return NotFound();
            return Ok(author);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(CreateAuthorsRequest authorRequest)
        {
            if (authorRequest is not null)
            {
                if (string.IsNullOrEmpty(authorRequest.Name))
                    return BadRequest("Category name is required.");
                if (authorRequest.BirthDate == default)
                    return BadRequest("Birth date is required.");

                var author = new Author
                {
                    Name = authorRequest.Name,
                    BirthDate = authorRequest.BirthDate
                };
                await _dbContext.Authors.AddAsync(author);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid Authors data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAuthor(UpdateAuthorsRequest authorRequest)
        {
            var author = await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == authorRequest.Id);
            if (author == null)
                return NotFound();
            author.Name = authorRequest.Name;
            author.BirthDate = authorRequest.BirthDate;
            _dbContext.Authors.Update(author);
            await _dbContext.SaveChangesAsync();
            return Ok(author);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _dbContext.Authors.FirstOrDefaultAsync(c => c.Id == id);
            if (author == null)
                return NotFound();
            _dbContext.Authors.Remove(author);
            await _dbContext.SaveChangesAsync();
            return Ok(author);
        }
    }
}
