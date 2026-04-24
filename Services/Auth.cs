using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.API.Db;
using Ecommerce.API.DTOs;
using Ecommerce.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.API.Services
{
    public class Auth
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _config;
        private readonly HttpResponse _res;

        public Auth(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
            _config = config;
          

        }
        public async Task<UserRegistrationResDto?> RegisterUserAsync(UserRegisterReqDto user)


        {
            if (await _context.Users.AnyAsync<User>(u => u.Email == user.Email))
                throw new ApplicationException("User already registered via this Email!!!");

            //map dto to entity
            User userDoc = new User
            {
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
            };

            userDoc.HashedPassword = _passwordHasher.HashPassword(userDoc, user.Password);

            _context.Users.Add(userDoc);
            await _context.SaveChangesAsync();

            return new UserRegistrationResDto { Id=userDoc.Id, Name=userDoc.Name,Email=userDoc.Email, HashedPassword=userDoc.HashedPassword,Role=userDoc.Role};
        }

        public async Task<string> LogInUserAsync(UserLoginReqDto user)

        {
            User? userFromDb = await _context.Users.FirstOrDefaultAsync<User>(u => u.Email == user.Email);


            if (userFromDb==null) throw new ApplicationException("User not registered yet!!");

            //password match check
            if (_passwordHasher.VerifyHashedPassword(userFromDb, userFromDb.HashedPassword, user.Password) != PasswordVerificationResult.Success)
                throw new ApplicationException("Password mismatched!!!");


           string jwtToken= GenerateJWT(userFromDb);

            return jwtToken;


           
        }


        private string GenerateJWT(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config.GetValue<string>("AppSettings:Token")!));

            var creds= new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                
            };

            var tokenDescriptor = new JwtSecurityToken(
                    issuer:_config.GetValue<string>("AppSettings:Issuer"),
                    audience:_config.GetValue<string>("AppSettings:Audience"),
                    claims:claims,
                    expires:DateTime.UtcNow.AddDays(2),
                    signingCredentials:creds

                );

            return tokenHandler.WriteToken(tokenDescriptor);
            
        }
    }
}
