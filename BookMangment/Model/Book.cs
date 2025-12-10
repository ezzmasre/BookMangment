namespace BookMangment.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public int PublisherId { get; set; }
        public Publisher publisher { get; set; }
        public List<Book_Author> book_Authors { get; set; }



    }
}
