
namespace ShipmentManagementAPI.DTOs
{
    public class ShipmentSearchDto
    {
        // Search filters
        public string? ShipmentNumber { get; set; }

        public string? CustomerName { get; set; }

        public string? Origin { get; set; }

        public string? Destination { get; set; }

        public string? Mode { get; set; }

        public string? Status { get; set; }

        public int? BranchId { get; set; }

        public int? AssignedEmployeeId { get; set; }

        // Date filters
        public DateTime? DepartureFrom { get; set; }

        public DateTime? DepartureTo { get; set; }

        public DateTime? ArrivalFrom { get; set; }

        public DateTime? ArrivalTo { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        // Sorting
        public string SortBy { get; set; } = "CreatedAt";

        public bool SortDescending { get; set; } = true;
    }
}
