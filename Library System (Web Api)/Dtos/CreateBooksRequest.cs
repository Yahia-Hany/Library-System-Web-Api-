namespace Library_System__Web_Api_.Dtos
{
    public class CreateBooksRequest
    {
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int AuthorId { get; set; }
    }
}
