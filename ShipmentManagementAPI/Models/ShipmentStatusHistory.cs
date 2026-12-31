
using System.ComponentModel.DataAnnotations;

namespace ShipmentManagementAPI.Models
{
    public class ShipmentStatusHistory
    {
        public int Id { get; set; }

        public int ShipmentId { get; set; }

        [MaxLength(30)]
        public string PreviousStatus { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string NewStatus { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }

        [MaxLength(100)]
        public string ChangedBy { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        // Navigation property
        public Shipment? Shipment { get; set; }
    }
}
