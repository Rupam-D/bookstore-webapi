namespace Ecommerce.API.DTOs
{
    public class UserRegistrationResDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Email { get; set; } = String.Empty;
        public string HashedPassword { get; set; } = String.Empty;

        public string Role {  get; set; }  = String.Empty;

        
    }
}
