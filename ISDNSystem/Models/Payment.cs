using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        public int OrderID { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string? PaymentMethod { get; set; }

        [Required]
        [Range(0, 999999.99)]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        public int? ProcessedBy { get; set; }

        // Navigation properties
        [ForeignKey("OrderID")]
        public Order? Order { get; set; }

        [ForeignKey("ProcessedBy")]
        public User? Processor { get; set; }
    }
}