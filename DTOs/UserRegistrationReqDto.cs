namespace Ecommerce.API.DTOs
{
    public class UserRegisterReqDto
    {
        public string Name { get; set; }=String.Empty;
        public string Email { get; set; } = String.Empty;   
        public string Password {  get; set; }  = String.Empty;

        public string Role { get; set; } = String.Empty;


    }
}
