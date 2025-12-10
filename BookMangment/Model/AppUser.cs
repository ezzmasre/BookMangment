using Microsoft.AspNetCore.Identity;

namespace BookMangment.Model
{
    public class AppUser:IdentityUser
    {
        public string Custom { get; set; }
    }
}
