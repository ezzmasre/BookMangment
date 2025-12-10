using System.ComponentModel.DataAnnotations.Schema;

namespace BookMangment.Model
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public String UserId { get; set; }
        public String Token { get; set; }

        public String JwtId { get; set; }
        public bool IsRevok { get; set; }

        public DateTime DateAdd { get; set; }
        public DateTime DateExpire { get; set; }
        [ForeignKey  (nameof(UserId))]
        public AppUser User { get; set; }




    }
}
