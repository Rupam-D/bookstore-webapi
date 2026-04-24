using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Entities
{
    public class Books
    {
        [Key] public int BookId { get; set; }
        [Required] public string BookName { get; set; }=String.Empty;

        public int AuthorId {  get; set; }
        public Author Author { get; set; }
        
    }
}
