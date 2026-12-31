
using ShipmentManagementAPI.DTOs;
using ShipmentManagementAPI.Models;
using ShipmentManagementAPI.Repositories;

namespace ShipmentManagementAPI.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly IShipmentRepository _repository;

        public ShipmentService(IShipmentRepository repository)
        {
            _repository = repository;
        }

        // Create Shipment
        public async Task<Shipment> CreateShipmentAsync(
            CreateShipmentDto dto)
        {
            if (dto.ExpectedArrivalDate <= dto.ExpectedDepartureDate)
            {
                throw new ArgumentException(
                    "Arrival date must be later than departure date.");
            }

            if (dto.EstimatedRevenue < 0 ||
                dto.EstimatedCost < 0)
            {
                throw new ArgumentException(
                    "Revenue and cost cannot be negative.");
            }

            string shipmentNumber;

            do
            {
                shipmentNumber =
                    $"SHP-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";

            } while (await _repository
                .ShipmentNumberExistsAsync(shipmentNumber));

            var shipment = new Shipment
            {
                ShipmentNumber = shipmentNumber,
                CustomerName = dto.CustomerName.Trim(),
                Origin = dto.Origin.Trim(),
                Destination = dto.Destination.Trim(),
                Mode = dto.Mode,
                Status = ShipmentStatus.Draft,
                EstimatedRevenue = dto.EstimatedRevenue,
                EstimatedCost = dto.EstimatedCost,
                BranchId = dto.BranchId,
                AssignedEmployeeId = dto.AssignedEmployeeId,
                ExpectedDepartureDate = dto.ExpectedDepartureDate,
                ExpectedArrivalDate = dto.ExpectedArrivalDate,
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(shipment);
        }

        // Get Shipment By ID
        public async Task<Shipment?> GetShipmentByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid shipment ID.");
            }

            return await _repository.GetByIdAsync(id);
        }

        // Search Shipments
        public async Task<ShipmentSearchResponseDto> SearchShipmentsAsync(
            ShipmentSearchDto search)
        {
            if (search.PageNumber < 1)
            {
                throw new ArgumentException(
                    "Page number must be greater than zero.");
            }

            if (search.PageSize < 1 || search.PageSize > 100)
            {
                throw new ArgumentException(
                    "Page size must be between 1 and 100.");
            }

            var result = await _repository.SearchAsync(search);

            var response = new ShipmentSearchResponseDto
            {
                Items = result.Items.Select(s => new ShipmentResponseDto
                {
                    Id = s.Id,
                    ShipmentNumber = s.ShipmentNumber,
                    CustomerName = s.CustomerName,
                    Origin = s.Origin,
                    Destination = s.Destination,
                    Mode = s.Mode,
                    Status = s.Status,
                    EstimatedRevenue = s.EstimatedRevenue,
                    EstimatedCost = s.EstimatedCost,
                    EstimatedProfit =
                        s.EstimatedRevenue - s.EstimatedCost,
                    BranchId = s.BranchId,
                    AssignedEmployeeId = s.AssignedEmployeeId,
                    ExpectedDepartureDate = s.ExpectedDepartureDate,
                    ExpectedArrivalDate = s.ExpectedArrivalDate,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                }).ToList(),

                TotalCount = result.TotalCount,
                PageNumber = search.PageNumber,
                PageSize = search.PageSize,

                TotalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)search.PageSize)
            };

            return response;
        }


        public async Task<Shipment?> UpdateShipmentStatusAsync(
            int id,
            UpdateShipmentStatusDto dto)
        {
            var shipment = await _repository.GetByIdAsync(id);

            if (shipment == null)
            {
                return null;
            }

            string oldStatus = shipment.Status;
            string newStatus = dto.NewStatus.Trim();

            bool isValidTransition = oldStatus switch
            {
                ShipmentStatus.Draft =>
                    newStatus == ShipmentStatus.Booked ||
                    newStatus == ShipmentStatus.Cancelled,

                ShipmentStatus.Booked =>
                    newStatus == ShipmentStatus.InTransit ||
                    newStatus == ShipmentStatus.Cancelled,

                ShipmentStatus.InTransit =>
                    newStatus == ShipmentStatus.CustomsClearance ||
                    newStatus == ShipmentStatus.Delivered ||
                    newStatus == ShipmentStatus.Cancelled,

                ShipmentStatus.CustomsClearance =>
                    newStatus == ShipmentStatus.Delivered ||
                    newStatus == ShipmentStatus.Cancelled,

                ShipmentStatus.Delivered =>
                    newStatus == ShipmentStatus.Closed,

                _ => false
            };

            if (!isValidTransition)
            {
                throw new ArgumentException(
                    $"Invalid status transition from {oldStatus} to {newStatus}.");
            }

            shipment.Status = newStatus;
            shipment.UpdatedAt = DateTime.UtcNow;

            var history = new ShipmentStatusHistory
            {
                ShipmentId = shipment.Id,
                PreviousStatus = oldStatus,
                NewStatus = newStatus,
                ChangedAt = DateTime.UtcNow,
                ChangedBy = dto.ChangedBy.Trim(),
                Remarks = dto.Remarks
            };

            await _repository.AddStatusHistoryAsync(history);
            await _repository.SaveChangesAsync();

            return shipment;
        }
        public async Task<List<ShipmentStatusHistoryDto>> GetStatusHistoryAsync(
    int shipmentId)
        {
            if (shipmentId <= 0)
            {
                throw new ArgumentException("Invalid shipment ID.");
            }

            var history = await _repository.GetStatusHistoryAsync(shipmentId);

            return history.Select(h => new ShipmentStatusHistoryDto
            {
                Id = h.Id,
                ShipmentId = h.ShipmentId,
                PreviousStatus = h.PreviousStatus,
                NewStatus = h.NewStatus,
                ChangedAt = h.ChangedAt,
                ChangedBy = h.ChangedBy,
                Remarks = h.Remarks
            }).ToList();
        }

        public async Task<ShipmentSummaryDto> GetSummaryAsync()
        {
            return await _repository.GetSummaryAsync();
        }
    }
}
