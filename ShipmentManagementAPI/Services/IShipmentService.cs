
using ShipmentManagementAPI.DTOs;
using ShipmentManagementAPI.Models;

using ShipmentManagementAPI.DTOs;
namespace ShipmentManagementAPI.Services
{
    public interface IShipmentService
    {
        Task<Shipment> CreateShipmentAsync(CreateShipmentDto dto);

        Task<Shipment?> GetShipmentByIdAsync(int id);

        Task<ShipmentSearchResponseDto> SearchShipmentsAsync(
            ShipmentSearchDto search);

        Task<Shipment?> UpdateShipmentStatusAsync(
    int id,
    UpdateShipmentStatusDto dto);

        Task<List<ShipmentStatusHistoryDto>> GetStatusHistoryAsync(
    int shipmentId);

        Task<ShipmentSummaryDto> GetSummaryAsync();
    }
}
