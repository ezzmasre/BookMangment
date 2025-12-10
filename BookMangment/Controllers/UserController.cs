using BookMangment.Data;
using BookMangment.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static BookMangment.DTO.PublisherDTOs;

namespace BookMangment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly DbContextApp context;
        private readonly IConfiguration configuration;
        private readonly TokenValidationParameters tokenValidationParameters;
       public UserController(UserManager<AppUser> _user, RoleManager<IdentityRole> _roleManager, DbContextApp _context, IConfiguration _configuration, TokenValidationParameters _tokenValidationParameters)
        {
            userManager = _user;
            roleManager = _roleManager;
            context = _context;
            configuration = _configuration;
            tokenValidationParameters = _tokenValidationParameters;

        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto registerUserDto)
        {
            var UserExist = await userManager.FindByEmailAsync(registerUserDto.Email);
            if (UserExist != null)
                return BadRequest($"User {registerUserDto.Email} is already exist");
            AppUser NewUser = new AppUser()
            {
                Email = registerUserDto.Email,
                UserName = registerUserDto.UserName,
                SecurityStamp = Guid.NewGuid().ToString(),
                Custom = "hi"
            };
            var result = await userManager.CreateAsync(NewUser, registerUserDto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest($"User creation failed: {errors}");
            }
            return Ok("User Created Succefull");

        }
        [HttpPost("Login")]
        public async Task<IActionResult> login(String email,string  password)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null && await userManager.CheckPasswordAsync(user, password))
            {
                var tokenvalus = await GenreateJWTToken(user);
                return Ok(tokenvalus);
            }
            return Unauthorized();




        }
     
      

        private async Task<AuthResult> GenreateJWTToken(AppUser user)
        {
            var authclaim = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.UserName),
              new Claim(ClaimTypes.NameIdentifier,user.Id),
                   new Claim(ClaimTypes.Name,user.UserName),
new Claim(JwtRegisteredClaimNames.Email,user.Email),
new Claim(JwtRegisteredClaimNames.Sub,user.Email),
new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };
            var authsignkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]));
            var token = new JwtSecurityToken(
                issuer: configuration["JWT:Issuer"],
                audience: configuration["JWT:Audience"],
                expires: DateTime.UtcNow.AddMinutes(1),
                claims: authclaim,
                signingCredentials: new SigningCredentials(authsignkey, SecurityAlgorithms.HmacSha256)
                );
            var jwttoken = new JwtSecurityTokenHandler().WriteToken(token);
            var refreshtoken = new RefreshToken()
            {
                JwtId = token.Id,
                IsRevok = false,
                UserId = user.Id,
                DateAdd = DateTime.UtcNow,
                DateExpire = DateTime.UtcNow.AddMonths(6),
                Token = Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString()
            };
            await context.refreshTokens.AddAsync(refreshtoken);
            await context.SaveChangesAsync();
            return new AuthResult()
            {
                Token = jwttoken,
                RefreshToken = refreshtoken.Token,
                DateExpire = token.ValidTo
            };
        }
    }
}
