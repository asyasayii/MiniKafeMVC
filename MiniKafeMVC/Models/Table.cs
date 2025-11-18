using System.ComponentModel.DataAnnotations;
namespace MiniKafeMVC.Models
{
    public class Table
    {
        public int Id { get; set; }
        [Required, MaxLength(50)] public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = "Boş";
    }
}