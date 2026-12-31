
namespace ShipmentManagementAPI.DTOs
{
    public class ShipmentResponseDto
    {
        public int Id { get; set; }

        public string ShipmentNumber { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string Origin { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public string Mode { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public decimal EstimatedRevenue { get; set; }

        public decimal EstimatedCost { get; set; }

        public decimal EstimatedProfit { get; set; }

        public int BranchId { get; set; }

        public int AssignedEmployeeId { get; set; }

        public DateTime ExpectedDepartureDate { get; set; }

        public DateTime ExpectedArrivalDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
