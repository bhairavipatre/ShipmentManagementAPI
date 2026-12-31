
using Microsoft.AspNetCore.Mvc;
using ShipmentManagementAPI.DTOs;
using ShipmentManagementAPI.Services;
using ShipmentManagementAPI.DTOs;

namespace ShipmentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipment(
            [FromBody] CreateShipmentDto dto)
        {
            try
            {
                var shipment =
                    await _shipmentService.CreateShipmentAsync(dto);

                return CreatedAtAction(
                    nameof(GetShipmentById),
                    new { id = shipment.Id },
                    shipment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        //[HttpGet("{id:int}")]
        //public IActionResult GetShipmentById(int id)
        //{
        //    return NotFound(new
        //    {
        //        message = "Shipment retrieval will be implemented in the next step."
        //    });
        //}

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetShipmentById(int id)
        {
            var shipment =
                await _shipmentService.GetShipmentByIdAsync(id);

            if (shipment == null)
            {
                return NotFound(new
                {
                    message = "Shipment not found."
                });
            }

            return Ok(new
            {
                shipment.Id,
                shipment.ShipmentNumber,
                shipment.CustomerName,
                shipment.Origin,
                shipment.Destination,
                shipment.Mode,
                shipment.Status,
                shipment.EstimatedRevenue,
                shipment.EstimatedCost,
                EstimatedProfit =
                    shipment.EstimatedRevenue - shipment.EstimatedCost,
                shipment.BranchId,
                shipment.AssignedEmployeeId,
                shipment.ExpectedDepartureDate,
                shipment.ExpectedArrivalDate,
                shipment.CreatedAt,
                shipment.UpdatedAt
            });
        }




        [HttpGet("search")]
        public async Task<IActionResult> SearchShipments(
            [FromQuery] ShipmentSearchDto search)
        {
            try
            {
                var result =
                    await _shipmentService.SearchShipmentsAsync(search);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateShipmentStatus(
            int id,
            [FromBody] UpdateShipmentStatusDto dto)
        {
            try
            {
                var shipment =
                    await _shipmentService.UpdateShipmentStatusAsync(id, dto);

                if (shipment == null)
                {
                    return NotFound(new
                    {
                        message = "Shipment not found."
                    });
                }

                return Ok(new
                {
                    message = "Shipment status updated successfully.",
                    shipment.Id,
                    shipment.ShipmentNumber,
                    shipment.Status,
                    shipment.UpdatedAt
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [HttpGet("{id:int}/history")]
        public async Task<IActionResult> GetStatusHistory(int id)
        {
            try
            {
                var shipment = await _shipmentService.GetShipmentByIdAsync(id);

                if (shipment == null)
                {
                    return NotFound(new
                    {
                        message = "Shipment not found."
                    });
                }

                var history = await _shipmentService.GetStatusHistoryAsync(id);

                return Ok(history);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }



        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _shipmentService.GetSummaryAsync();

            return Ok(summary);
        }

    }
}
