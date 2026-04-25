using Ecommerce.API.DTOs;
using Ecommerce.API.Entities;
using Ecommerce.API.Services;
using Ecommerce.API.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthControllers : ControllerBase     
    {
        private readonly Auth _auth;

        public AuthControllers(Auth authService)
        {
            _auth=authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserRegistrationResDto>> RegisterAsync(string Name, string Email, string Password, string ConfirmPassword, UserRoleEnum Role)
        {
            if (string.IsNullOrEmpty(Name)) return BadRequest("Name is required!");
            if (string.IsNullOrEmpty(Email)) return BadRequest("Email is required!");
            if (string.IsNullOrEmpty(Password)) return BadRequest("Password is required!");
            
            if (!Password.Equals(ConfirmPassword)) return BadRequest("Password and ConfirmPassword is different!");

            UserRegisterReqDto user =new UserRegisterReqDto{Name=Name,Email=Email, Password=Password, Role=Role.ToString()};
            UserRegistrationResDto userRes = await _auth.RegisterUserAsync(user);
            return Ok(userRes);
                
        }


        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResDto>> LogInAsync( string Email, string Password)
        {
            
            if (string.IsNullOrEmpty(Email)) return BadRequest("Email is required!");
            if (string.IsNullOrEmpty(Password)) return BadRequest("Password is required!");
            

            UserLoginReqDto user = new UserLoginReqDto { Email = Email, Password = Password };
           //string token = await _auth.LogInUserAsync(user);
           UserLoginResDto logInRes = await _auth.LogInUserAsync(user);
            //_ctx.Response.Cookies.Append("hello", "world");
            Response.Headers.Append("Set-Cookie", "ManualTest=123; path=/");
            //Console.WriteLine(Response.Cookies);
            Response.Cookies.Append("hellow", "world");
            //Response.Cookies.Append("AuthToken", token, new CookieOptions
            //{
            //    HttpOnly = true,
                
            //    SameSite = SameSiteMode.Lax,
            //});
            return Ok(new {message="Login successfull!!", logInRes });

        }


        [HttpPost("token-refresh")]
        [Authorize]
        public async Task<ActionResult<NewAccessTokenGenerateResDto>> GetNewAccessToken(int UserId, string RefreshToken)
        {
            if (UserId == null || RefreshToken == null) return BadRequest("UserId and RefreshToken need to generate new AccessToken");
            NewAccessTokenGenerateResDto res=await _auth.GenerateNewAccessTokenAsync(UserId, RefreshToken);

            return Ok(res);

        }

        [HttpPost("authorozed")]
        [Authorize ]
        public async Task<ActionResult> AuthCheck()
        {
            return Ok(new { message = "Authenticated" });
        }

        [HttpPost("admin")]
        [Authorize(Roles ="Admin, Seller")]
        public async Task<ActionResult> AdminOnly()
        {
            return Ok(new { message = "Hello Admin and Seller" });
        }
    }
}
