
using ShipmentManagementAPI.Models;
using ShipmentManagementAPI.DTOs;

namespace ShipmentManagementAPI.Repositories
{
    public interface IShipmentRepository
    {
        Task<bool> ShipmentNumberExistsAsync(string shipmentNumber);

        Task<Shipment> CreateAsync(Shipment shipment);

        Task<Shipment?> GetByIdAsync(int id);

        Task<(List<Shipment> Items, int TotalCount)>
            SearchAsync(ShipmentSearchDto search);

        Task<ShipmentStatusHistory> AddStatusHistoryAsync(
    ShipmentStatusHistory history);

        Task SaveChangesAsync();

        Task<List<ShipmentStatusHistory>> GetStatusHistoryAsync(
    int shipmentId);

        Task<ShipmentSummaryDto> GetSummaryAsync();
    }
}
