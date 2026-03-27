namespace Library_System__Web_Api_.Dtos
{
    public class UpdateBooksRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int AuthorId { get; set; }
    }
}
