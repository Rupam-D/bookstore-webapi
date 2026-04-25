namespace Ecommerce.API.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }=String.Empty;
        public string Email { get; set; } = String.Empty;
        public string HashedPassword { get; set; }=String.Empty;

        public string Role { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; }=DateTime.Now;

        public string RefreshToken {  get; set; }=String.Empty;
        public DateTime RefreshTokenExpirary {  get; set; }




    }
}
