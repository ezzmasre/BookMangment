namespace BookMangment.DTO
{
    public class AuthorDTOs
    {
        public class AuthorCreateDto
        {
            public string Name { get; set; }
        }

        public class AuthorUpdateDto
        {
            public string Name { get; set; }
        }

        public class AuthorResponseDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
   
}
