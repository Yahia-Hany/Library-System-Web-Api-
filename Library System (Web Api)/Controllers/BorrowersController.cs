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
    public class BorrowersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public BorrowersController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetBorrowers()
        {
            var borrower = await _dbContext.Borrowers.ToListAsync();
            return Ok(borrower);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Getborrower(int id)
        {
            var borrower = await _dbContext.Borrowers.FirstOrDefaultAsync(b => b.Id == id);
            if (borrower == null)
                return NotFound();
            return Ok(borrower);
        }
        [HttpPost]
        public async Task<IActionResult> Createborrower(CreateBorrowersRequest borrowerRequest)
        {
            if (borrowerRequest is not null)
            {
                if (string.IsNullOrEmpty(borrowerRequest.Name))
                    return BadRequest(" Name is required.");
                if (borrowerRequest.MembersgipDate == default)
                    return BadRequest("Membership date is required.");

                var borrower = new Borrower
                {
                    Name = borrowerRequest.Name,
                    MembersgipDate = borrowerRequest.MembersgipDate
                };
                await _dbContext.Borrowers.AddAsync(borrower);
                await _dbContext.SaveChangesAsync();
                return Created();
            }
            return BadRequest("Invalid borrower data.");
        }
        [HttpPut]
        public async Task<IActionResult> Updateborrower(UpdateBorrowersRequest borrowerRequest)
        {
            var borrower = await _dbContext.Borrowers.FirstOrDefaultAsync(b => b.Id == borrowerRequest.Id);
            if (borrower == null)
                return NotFound();
            borrower.Name = borrowerRequest.Name;
            borrower.MembersgipDate = borrowerRequest.MembersgipDate;
            _dbContext.Borrowers.Update(borrower);
            await _dbContext.SaveChangesAsync();
            return Ok(borrower);

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBorrower(int id)
        {
            var borrower = await _dbContext.Borrowers.FirstOrDefaultAsync(b => b.Id == id);
            if (borrower == null)
                return NotFound();
            _dbContext.Borrowers.Remove(borrower);
            await _dbContext.SaveChangesAsync();
            return Ok(borrower);
        }
    }
}
