
using Moq;
using Xunit;
using ShipmentManagementAPI.DTOs;
using ShipmentManagementAPI.Models;
using ShipmentManagementAPI.Repositories;
using ShipmentManagementAPI.Services;

namespace ShipmentManagementAPI.Tests
{
    public class ShipmentServiceTests
    {
        private readonly Mock<IShipmentRepository> _repositoryMock;
        private readonly ShipmentService _service;

        public ShipmentServiceTests()
        {
            _repositoryMock = new Mock<IShipmentRepository>();

            _service = new ShipmentService(
                _repositoryMock.Object);
        }

        // Test 1: Successful shipment creation
        [Fact]
        public async Task CreateShipment_ValidData_ReturnsShipment()
        {
            var dto = new CreateShipmentDto
            {
                CustomerName = "ABC Logistics",
                Origin = "Mumbai",
                Destination = "Dubai",
                Mode = "Air",
                EstimatedRevenue = 50000,
                EstimatedCost = 30000,
                BranchId = 1,
                AssignedEmployeeId = 101,
                ExpectedDepartureDate =
                    new DateTime(2027, 1, 5, 10, 0, 0),
                ExpectedArrivalDate =
                    new DateTime(2027, 1, 7, 10, 0, 0)
            };

            _repositoryMock
                .Setup(r => r.ShipmentNumberExistsAsync(
                    It.IsAny<string>()))
                .ReturnsAsync(false);

            _repositoryMock
                .Setup(r => r.CreateAsync(It.IsAny<Shipment>()))
                .ReturnsAsync((Shipment shipment) => shipment);

            var result = await _service.CreateShipmentAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("ABC Logistics", result.CustomerName);
            Assert.Equal(ShipmentStatus.Draft, result.Status);
            Assert.StartsWith("SHP-", result.ShipmentNumber);

            _repositoryMock.Verify(
                r => r.CreateAsync(It.IsAny<Shipment>()),
                Times.Once);
        }

        // Test 2: Invalid departure and arrival dates
        [Fact]
        public async Task CreateShipment_InvalidDates_ThrowsException()
        {
            var dto = new CreateShipmentDto
            {
                CustomerName = "ABC Logistics",
                Origin = "Mumbai",
                Destination = "Dubai",
                Mode = "Air",
                EstimatedRevenue = 50000,
                EstimatedCost = 30000,
                BranchId = 1,
                AssignedEmployeeId = 101,
                ExpectedDepartureDate =
                    new DateTime(2027, 1, 7),
                ExpectedArrivalDate =
                    new DateTime(2027, 1, 5)
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateShipmentAsync(dto));

            _repositoryMock.Verify(
                r => r.CreateAsync(It.IsAny<Shipment>()),
                Times.Never);
        }

        // Test 3: Invalid shipment status transition
        [Fact]
        public async Task UpdateStatus_InvalidTransition_ThrowsException()
        {
            var shipment = new Shipment
            {
                Id = 1,
                ShipmentNumber = "SHP-TEST123",
                CustomerName = "ABC Logistics",
                Origin = "Mumbai",
                Destination = "Dubai",
                Mode = "Air",
                Status = "Closed"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(shipment);

            var dto = new UpdateShipmentStatusDto
            {
                NewStatus = "Booked",
                ChangedBy = "Admin",
                Remarks = "Invalid transition test"
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.UpdateShipmentStatusAsync(1, dto));

            _repositoryMock.Verify(
                r => r.SaveChangesAsync(),
                Times.Never);
        }

        // Test 4: Management summary
        [Fact]
        public async Task GetSummary_ReturnsCorrectSummary()
        {
            var expectedSummary = new ShipmentSummaryDto
            {
                TotalShipments = 3,

                ShipmentsByStatus = new Dictionary<string, int>
                {
                    { "Draft", 1 },
                    { "Booked", 1 },
                    { "Delivered", 1 }
                },

                TotalEstimatedRevenue = 150000,
                TotalEstimatedCost = 90000,
                TotalEstimatedProfit = 60000,
                DelayedShipmentCount = 0
            };

            _repositoryMock
                .Setup(r => r.GetSummaryAsync())
                .ReturnsAsync(expectedSummary);

            var result = await _service.GetSummaryAsync();

            Assert.Equal(3, result.TotalShipments);
            Assert.Equal(150000, result.TotalEstimatedRevenue);
            Assert.Equal(90000, result.TotalEstimatedCost);
            Assert.Equal(60000, result.TotalEstimatedProfit);
            Assert.Equal(0, result.DelayedShipmentCount);
        }
    }
}
