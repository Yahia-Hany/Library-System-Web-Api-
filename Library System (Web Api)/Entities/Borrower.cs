namespace Library_System__Web_Api_.Entities
{
    public class Borrower
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime MembersgipDate { get; set; }
        public List<Loan> Loans { get; set; }
    }
}
