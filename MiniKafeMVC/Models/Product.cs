using System.ComponentModel.DataAnnotations;
namespace MiniKafeMVC.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        [Range(0, 9999.99)] public decimal Price { get; set; }
        [MaxLength(50)] public string? Category { get; set; }
    }
}