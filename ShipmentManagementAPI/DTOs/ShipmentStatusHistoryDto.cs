
namespace ShipmentManagementAPI.DTOs
{
    public class ShipmentStatusHistoryDto
    {
        public int Id { get; set; }

        public int ShipmentId { get; set; }

        public string PreviousStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }

        public string ChangedBy { get; set; } = string.Empty;

        public string? Remarks { get; set; }
    }
}
