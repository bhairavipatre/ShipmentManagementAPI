
using Microsoft.EntityFrameworkCore;
using ShipmentManagementAPI.Data;
using ShipmentManagementAPI.DTOs;
using ShipmentManagementAPI.Models;

namespace ShipmentManagementAPI.Repositories
{
    public class ShipmentRepository : IShipmentRepository
    {
        private readonly ApplicationDbContext _context;

        public ShipmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ShipmentNumberExistsAsync(
            string shipmentNumber)
        {
            return await _context.Shipments
                .AnyAsync(s => s.ShipmentNumber == shipmentNumber);
        }

        public async Task<Shipment> CreateAsync(Shipment shipment)
        {
            await _context.Shipments.AddAsync(shipment);
            await _context.SaveChangesAsync();

            return shipment;
        }

        public async Task<Shipment?> GetByIdAsync(int id)
        {
            return await _context.Shipments
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<(List<Shipment> Items, int TotalCount)>
            SearchAsync(ShipmentSearchDto search)
        {
            IQueryable<Shipment> query =
                _context.Shipments.AsNoTracking();

            // Shipment number filter
            if (!string.IsNullOrWhiteSpace(search.ShipmentNumber))
            {
                query = query.Where(s =>
                    s.ShipmentNumber.Contains(search.ShipmentNumber));
            }

            // Customer filter
            if (!string.IsNullOrWhiteSpace(search.CustomerName))
            {
                query = query.Where(s =>
                    s.CustomerName.Contains(search.CustomerName));
            }

            // Origin filter
            if (!string.IsNullOrWhiteSpace(search.Origin))
            {
                query = query.Where(s =>
                    s.Origin.Contains(search.Origin));
            }

            // Destination filter
            if (!string.IsNullOrWhiteSpace(search.Destination))
            {
                query = query.Where(s =>
                    s.Destination.Contains(search.Destination));
            }

            // Mode filter
            if (!string.IsNullOrWhiteSpace(search.Mode))
            {
                query = query.Where(s => s.Mode == search.Mode);
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(search.Status))
            {
                query = query.Where(s => s.Status == search.Status);
            }

            // Branch filter
            if (search.BranchId.HasValue)
            {
                query = query.Where(s =>
                    s.BranchId == search.BranchId.Value);
            }

            // Employee filter
            if (search.AssignedEmployeeId.HasValue)
            {
                query = query.Where(s =>
                    s.AssignedEmployeeId ==
                    search.AssignedEmployeeId.Value);
            }

            // Departure date filters
            if (search.DepartureFrom.HasValue)
            {
                query = query.Where(s =>
                    s.ExpectedDepartureDate >=
                    search.DepartureFrom.Value);
            }

            if (search.DepartureTo.HasValue)
            {
                query = query.Where(s =>
                    s.ExpectedDepartureDate <=
                    search.DepartureTo.Value);
            }

            // Arrival date filters
            if (search.ArrivalFrom.HasValue)
            {
                query = query.Where(s =>
                    s.ExpectedArrivalDate >=
                    search.ArrivalFrom.Value);
            }

            if (search.ArrivalTo.HasValue)
            {
                query = query.Where(s =>
                    s.ExpectedArrivalDate <=
                    search.ArrivalTo.Value);
            }

            // Count records before pagination
            int totalCount = await query.CountAsync();

            // Sorting
            query = search.SortBy.ToLowerInvariant() switch
            {
                "shipmentnumber" =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.ShipmentNumber)
                    : query.OrderBy(s => s.ShipmentNumber),

                "customername" =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.CustomerName)
                    : query.OrderBy(s => s.CustomerName),

                "revenue" =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.EstimatedRevenue)
                    : query.OrderBy(s => s.EstimatedRevenue),

                "departuredate" =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.ExpectedDepartureDate)
                    : query.OrderBy(s => s.ExpectedDepartureDate),

                "arrivaldate" =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.ExpectedArrivalDate)
                    : query.OrderBy(s => s.ExpectedArrivalDate),

                _ =>
                    search.SortDescending
                    ? query.OrderByDescending(s => s.CreatedAt)
                    : query.OrderBy(s => s.CreatedAt)
            };

            // Pagination at database level
            var items = await query
                .Skip((search.PageNumber - 1) * search.PageSize)
                .Take(search.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<ShipmentStatusHistory> AddStatusHistoryAsync(
    ShipmentStatusHistory history)
        {
            await _context.ShipmentStatusHistories.AddAsync(history);

            return history;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<ShipmentStatusHistory>> GetStatusHistoryAsync(
    int shipmentId)
        {
            return await _context.ShipmentStatusHistories
                .AsNoTracking()
                .Where(h => h.ShipmentId == shipmentId)
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();
        }


        public async Task<ShipmentSummaryDto> GetSummaryAsync()
        {
            var query = _context.Shipments.AsNoTracking();

            // Total shipments
            int totalShipments = await query.CountAsync();

            // Shipments grouped by status
            var shipmentsByStatus = await query
                .GroupBy(s => s.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(
                    x => x.Status,
                    x => x.Count);

            // Total revenue
            decimal totalRevenue =
                await query.SumAsync(s => (decimal?)s.EstimatedRevenue) ?? 0m;

            // Total cost
            decimal totalCost =
                await query.SumAsync(s => (decimal?)s.EstimatedCost) ?? 0m;

            // Delayed shipments
            int delayedShipmentCount = await query.CountAsync(s =>
                s.ExpectedArrivalDate < DateTime.UtcNow &&
                s.Status != ShipmentStatus.Delivered &&
                s.Status != ShipmentStatus.Closed &&
                s.Status != ShipmentStatus.Cancelled);

            return new ShipmentSummaryDto
            {
                TotalShipments = totalShipments,

                ShipmentsByStatus = shipmentsByStatus,

                TotalEstimatedRevenue = totalRevenue,

                TotalEstimatedCost = totalCost,

                TotalEstimatedProfit = totalRevenue - totalCost,

                DelayedShipmentCount = delayedShipmentCount
            };
        }

    }
}
