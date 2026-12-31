
using System.ComponentModel.DataAnnotations;

namespace ShipmentManagementAPI.DTOs
{
    public class UpdateShipmentStatusDto
    {
        [Required]
        public string NewStatus { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ChangedBy { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }
}
