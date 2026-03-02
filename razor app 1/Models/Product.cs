using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace razor_app_1.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [MinLength(20, ErrorMessage = "Description must be at least 20 characters long.")]
        [Required]
        public string Description { get; set; }

        public string Category { get; set; }
        [NotMapped]
        public IFormFile? Upload { get; set; }
        public string? ImageFileName { get; set; }
        public DateTime Created { get; set; }
        public int Sku { get; set; }



    }
}
