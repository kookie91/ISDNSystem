using System.ComponentModel.DataAnnotations;

namespace ISDNSystem.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(100)]
        public string? ProductName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(0, 999999.99)]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [StringLength(255)]
        public string? ImageURL { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
        public ICollection<StockTransfer>? StockTransfers { get; set; }
    }
}