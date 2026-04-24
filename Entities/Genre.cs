using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.Entities
{
    public class Genre
    {

        [Key] public int GenreId { get; set; }
        [Required] public string GenreName { get; set; }=String.Empty;
        public string GenreDesc { get; set; } =String.Empty;
    }
}
