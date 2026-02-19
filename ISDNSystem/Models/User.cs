using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        [StringLength(255)]
        public string? PasswordHash { get; set; }

        [Required]
        [StringLength(20)]
        public string? Role { get; set; } // Customer, RDC Staff, Logistics Staff, Head Office, Admin

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Customer fields
        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        public string? BusinessName { get; set; }

        // Staff fields
        public int? AssignedRDCID { get; set; }

        [StringLength(100)]
        public string? AssignedRegion { get; set; }

        // Logistics fields
        [StringLength(20)]
        public string? VehicleNumber { get; set; }

        [StringLength(50)]
        public string? LicenseNumber { get; set; }

        // Navigation properties
        [ForeignKey("AssignedRDCID")]
        public RDC? AssignedRDC { get; set; }
        public ICollection<Order>? Orders { get; set; }
        public ICollection<Payment>? ProcessedPayments { get; set; }
        public ICollection<Delivery>? AssignedDeliveries { get; set; }
        public ICollection<StockTransfer>? ApprovedTransfers { get; set; }
        public ICollection<ActivityLog>? ActivityLogs { get; set; }
    }
}