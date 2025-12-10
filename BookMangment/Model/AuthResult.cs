namespace BookMangment.Model
{
    public class AuthResult
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime DateExpire { get; set; }


    }
}
