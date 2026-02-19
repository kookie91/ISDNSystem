using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class Delivery
    {
        [Key]
        public int DeliveryID { get; set; }

        [Required]
        public int OrderID { get; set; }

        public DateTime? DeliveryDate { get; set; }

        [StringLength(20)]
        public string DeliveryStatus { get; set; } = "Scheduled";

        [Required]
        [StringLength(255)]
        public string? DeliveryAddress { get; set; }

        public decimal? CurrentLatitude { get; set; }

        public decimal? CurrentLongitude { get; set; }

        public DateTime? LastLocationUpdate { get; set; }

        public int? AssignedDriverID { get; set; }

        [StringLength(20)]
        public string? VehicleNumber { get; set; }

        public DateTime? EstimatedDeliveryTime { get; set; }

        public DateTime? ActualDeliveryTime { get; set; }

        [StringLength(255)]
        public string? CustomerNotes { get; set; }

        // Navigation properties
        [ForeignKey("OrderID")]
        public Order? Order { get; set; }

        [ForeignKey("AssignedDriverID")]
        public User? AssignedDriver { get; set; }
    }
}
