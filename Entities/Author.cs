using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Entities
{
    public class Author
    {
        [Key]public int AuthId { get; set; }
        public string AuthName { get; set; }=String.Empty;

        public ICollection<Books> Books { get; set; }=new List<Books>();

    }
}
