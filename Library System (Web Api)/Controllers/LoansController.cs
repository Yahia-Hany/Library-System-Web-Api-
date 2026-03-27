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
    public class LoansController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public LoansController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetLoans()
        {
            var loan = await _dbContext.Loans.ToListAsync();
            return Ok(loan);
        }
        [HttpGet("{bookId:int}/{borrowerId:int}")]
        public async Task<IActionResult> GetByIds(int bookId, int borrowerId)
        {
            var loan = await _dbContext.Loans
                .FirstOrDefaultAsync(l => l.BookId == bookId && l.BorrowerId == borrowerId);

            if (loan == null)
                return NotFound();

            return Ok(loan);
        }
        [HttpPost]
        public async Task<IActionResult> CreateLoan(CreateLoansRequest Loanrequest)
        {
            if (Loanrequest is not null)
            {
                if (Loanrequest.BookId <= 0)
                    return BadRequest("BookId is required.");

                if (Loanrequest.BorrowerId <= 0)
                    return BadRequest("BorrowerId is required.");

                if (Loanrequest.LoanDate == default)
                    return BadRequest(" Loan date is required.");
                if (Loanrequest.ReturnDate == default)
                    return BadRequest("return date is required");

                var loan = new Loan
                {
                    BookId = Loanrequest.BookId,
                    BorrowerId = Loanrequest.BorrowerId,
                    LoanDate = Loanrequest.LoanDate,
                    ReturnDate = Loanrequest.ReturnDate
                };

                await _dbContext.Loans.AddAsync(loan);
                await _dbContext.SaveChangesAsync();

                return Created();
            }

            return BadRequest("Invalid data.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateLoan(UpdateLoansRequest loanrequest)
        {
            var loan = await _dbContext.Loans
                .FirstOrDefaultAsync(l => l.BookId == loanrequest.BookId
                                        && l.BorrowerId == loanrequest.BorrowerId);

            if (loan == null)
                return NotFound();

            loan.LoanDate = loanrequest.LoanDate;
            loan.ReturnDate = loanrequest.ReturnDate;

            _dbContext.Loans.Update(loan);
            await _dbContext.SaveChangesAsync();

            return Ok(loan);
        }
        [HttpDelete("{BookId:int}/{BorrowerId:int}")]
        public async Task<IActionResult> DeleteLoan(int BookId, int BorrowerId)
        {
            var loan = await _dbContext.Loans
                .FirstOrDefaultAsync(l => l.BookId == BookId
                                        && l.BorrowerId == BorrowerId);

            if (loan == null)
                return NotFound();

            _dbContext.Loans.Remove(loan);
            await _dbContext.SaveChangesAsync();

            return Ok(loan);
        }
    }
}
