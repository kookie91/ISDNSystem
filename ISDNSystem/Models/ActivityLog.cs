using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISDNSystem.Models
{
    public class ActivityLog
    {
        [Key]
        public int LogID { get; set; }

        public int? UserID { get; set; }

        [StringLength(100)]
        public string? Action { get; set; }

        [StringLength(500)]
        public string? Details { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? IPAddress { get; set; }

        // Navigation property
        [ForeignKey("UserID")]
        public User? User { get; set; }
    }
}
