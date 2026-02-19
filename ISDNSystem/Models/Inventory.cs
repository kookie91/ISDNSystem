using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int RDCID { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;

        public int MinStockLevel { get; set; } = 10;

        public int MaxStockLevel { get; set; } = 1000;

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ProductID")]
        public Product? Product { get; set; }

        [ForeignKey("RDCID")]
        public RDC? RDC { get; set; }
    }
}
