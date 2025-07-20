using System.ComponentModel.DataAnnotations;

namespace ElasticSearchASPNetCoreSample.Model
{
    public class Product
    {
        [Key]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Product name cannot be null")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Price cannot be null")]
        public decimal Price { get; set; }
    }
}
