namespace Ecommerce.API.DTOs
{
    public class UserLoginResDto
    {
        public string Name {  get; set; }=String.Empty;
        public string Email { get; set; } = String.Empty;
        public string Role {  get; set; } = String.Empty;
        public string AccessToken {  get; set; }=String.Empty;
        public string RefreshToken {  get; set; }=String.Empty;
    }
}

