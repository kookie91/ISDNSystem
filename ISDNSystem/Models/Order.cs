using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        public int CustomerID { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime? EstimatedDeliveryDate { get; set; }

        public DateTime? ActualDeliveryDate { get; set; }

        [StringLength(20)]
        public string OrderStatus { get; set; } = "Pending";

        [Required]
        [Range(0, 999999.99)]
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(255)]
        public string? ShippingAddress { get; set; }

        public int? AssignedRDCID { get; set; }

        [StringLength(20)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        // Navigation properties
        [ForeignKey("CustomerID")]
        public User? Customer { get; set; }

        [ForeignKey("AssignedRDCID")]
        public RDC? AssignedRDC { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
        public Payment? Payment { get; set; }
        public Delivery? Delivery { get; set; }
    }
}
