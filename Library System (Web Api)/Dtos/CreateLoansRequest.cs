using Library_System__Web_Api_.Entities;

namespace Library_System__Web_Api_.Dtos
{
    public class CreateLoansRequest
    {
        public int BookId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
