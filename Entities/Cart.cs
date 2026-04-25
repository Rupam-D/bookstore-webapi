using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Entities
{
    public class Cart
    {
        [Key] public int CartId {  get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<CartItem> Items = new List<CartItem>();

    }
}
