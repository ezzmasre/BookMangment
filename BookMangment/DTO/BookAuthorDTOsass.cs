namespace BookMangment.DTOs
{
    public class BookAuthorCreateDto
    {
        public int BookId { get; set; }
        public int AuthorId { get; set; }
    }

    public class BookAuthorResponseDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
    }
}