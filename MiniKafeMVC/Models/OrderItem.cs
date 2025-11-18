using System.ComponentModel.DataAnnotations;
namespace MiniKafeMVC.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [Range(1, 99)] public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}