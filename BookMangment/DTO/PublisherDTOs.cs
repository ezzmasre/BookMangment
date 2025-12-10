using System.ComponentModel.DataAnnotations;

namespace BookMangment.DTO
{
    public class PublisherDTOs
    {
        public class PublisherCreateDto
        {
            public string Name { get; set; }
        }

        public class PublisherUpdateDto
        {
            public string Name { get; set; }
        }

        public class PublisherResponseDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        public class RegisterUserDto
        {
            [Required (ErrorMessage ="User name is required")]
            public string UserName { get; set; }
            [Required(ErrorMessage = "Email  is required")]

            public string Email { get; set; }
            [Required(ErrorMessage = "Password  is required")]

            public string Password { get; set; }

        }
    }
}
