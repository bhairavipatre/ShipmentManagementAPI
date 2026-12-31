
namespace ShipmentManagementAPI.DTOs
{
    public class ShipmentSummaryDto
    {
        public int TotalShipments { get; set; }

        public Dictionary<string, int> ShipmentsByStatus
        { get; set; } = new();

        public decimal TotalEstimatedRevenue { get; set; }

        public decimal TotalEstimatedCost { get; set; }

        public decimal TotalEstimatedProfit { get; set; }

        public int DelayedShipmentCount { get; set; }
    }
}
