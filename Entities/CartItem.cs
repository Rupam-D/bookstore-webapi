using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Entities
{
    public class CartItem
    {
        [Key] public int CartItemId {  get; set; }
         
        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        public int BookId {  get; set; }
        public Books? Books { get; set; }
        public int AddQty { get; set; }
    }
}
