using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        // optional: store image path
        public string ImagePath { get; set; }
    }
}
