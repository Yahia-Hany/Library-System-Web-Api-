namespace Library_System__Web_Api_.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public List<Loan> Loans { get; set; }
    }
}
