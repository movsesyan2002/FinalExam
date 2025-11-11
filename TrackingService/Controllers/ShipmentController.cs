using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceShared.Dtos.Shipment;

namespace TrackingService.Controllers;

[ApiController]
    [Route("api/[controller]")]
    public class ShipmentController : ControllerBase
    {
        private readonly IShipmentService _service;

        public ShipmentController(IShipmentService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(int id)
        {
            var shipment = await _service.GetByIdAsync(id);
            return shipment == null ? NotFound() : Ok(shipment);
        }

        [HttpGet("track/{trackingNumber}")]
        [AllowAnonymous]
        public async Task<IActionResult> Track(string trackingNumber)
        {
            var shipment = await _service.GetByTrackingNumberAsync(trackingNumber);
            return shipment == null ? NotFound() : Ok(shipment);
        }

        [HttpGet("filter")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Filter(
            [FromQuery] string? status,
            [FromQuery] string? destinationCountry,
            [FromQuery] int? carrierId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var shipments = await _service.FilterAsync(status, destinationCountry, carrierId, page, pageSize);
            return Ok(shipments);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,USer")]
        public async Task<IActionResult> Create([FromBody] CreateShipmentDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateShipmentDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }