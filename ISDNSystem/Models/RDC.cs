using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class RDC
    {
        [Key]
        public int RDCID { get; set; }

        [Required]
        [StringLength(50)]
        public string? RDCName { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        public string? ManagerName { get; set; }

        // Navigation properties
        public ICollection<User>? Users { get; set; }
        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<Order>? Orders { get; set; }
        public ICollection<StockTransfer>? SourceTransfers { get; set; }
        [NotMapped]
        public ICollection<StockTransfer>? DestinationTransfers { get; set; }
    }
}
