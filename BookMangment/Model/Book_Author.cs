namespace BookMangment.Model
{
    public class Book_Author
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book books { get; set; }
        public int AuthorId { get; set; }
        public Author author { get; set; }


    }
}
