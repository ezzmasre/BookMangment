// BookMangment/DTOs/BookDTOs.cs
namespace BookMangment.DTOs
{
    public class BookCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }  // Changed from int to string
        public int PublisherId { get; set; }  // Not nullable anymore
    }

    public class BookUpdateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }  // Changed from int to string
        public int PublisherId { get; set; }  // Not nullable anymore
    }

    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }  // Changed from int to string
        public int PublisherId { get; set; }  // Not nullable anymore
        public string PublisherName { get; set; }
        public List<AuthorInfoDto> Authors { get; set; } = new List<AuthorInfoDto>();
    }

    public class AuthorInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}