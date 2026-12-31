
using System.ComponentModel.DataAnnotations;

namespace ShipmentManagementAPI.Models
{
    public class Shipment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string ShipmentNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Mode { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Draft";

        public decimal EstimatedRevenue { get; set; }

        public decimal EstimatedCost { get; set; }

        public int BranchId { get; set; }

        public int AssignedEmployeeId { get; set; }

        public DateTime ExpectedDepartureDate { get; set; }

        public DateTime ExpectedArrivalDate { get; set; }
        
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<ShipmentStatusHistory>
            StatusHistories
        { get; set; }
            = new List<ShipmentStatusHistory>();
    }
}
