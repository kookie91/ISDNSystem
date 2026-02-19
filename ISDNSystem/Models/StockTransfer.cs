using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class StockTransfer
    {
        [Key]
        public int TransferID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int SourceRDCID { get; set; }

        [Required]
        public int DestinationRDCID { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime TransferDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public int? ApprovedBy { get; set; }

        [StringLength(255)]
        public string? Notes { get; set; }

        // Navigation properties
        [ForeignKey("ProductID")]
        public Product? Product { get; set; }

        [ForeignKey("SourceRDCID")]
        public RDC? SourceRDC { get; set; }

        [NotMapped]
        public RDC? DestinationRDC { get; set; }

        [ForeignKey("ApprovedBy")]
        public User? Approver { get; set; }
    }
}