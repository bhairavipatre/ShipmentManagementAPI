
namespace ShipmentManagementAPI.DTOs
{
    public class ShipmentSearchResponseDto
    {
        public List<ShipmentResponseDto> Items { get; set; }
            = new List<ShipmentResponseDto>();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
    }
}
