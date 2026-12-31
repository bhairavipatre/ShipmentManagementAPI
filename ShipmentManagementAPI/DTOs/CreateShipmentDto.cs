
using System.ComponentModel.DataAnnotations;

namespace ShipmentManagementAPI.DTOs
{
    public class CreateShipmentDto
    {
        [Required]
        [StringLength(150)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Air|Sea|Road|Rail)$",
            ErrorMessage = "Mode must be Air, Sea, Road or Rail.")]
        public string Mode { get; set; } = string.Empty;

        [Range(0, 9999999999999999.99)]
        public decimal EstimatedRevenue { get; set; }

        [Range(0, 9999999999999999.99)]
        public decimal EstimatedCost { get; set; }

        [Range(1, int.MaxValue)]
        public int BranchId { get; set; }

        [Range(1, int.MaxValue)]
        public int AssignedEmployeeId { get; set; }

        public DateTime ExpectedDepartureDate { get; set; }

        public DateTime ExpectedArrivalDate { get; set; }
    }
}
