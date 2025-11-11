using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceShared.Dtos.StatusUpdate;

namespace TrackingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusUpdateController : ControllerBase
{
    private readonly IStatusUpdateService _service;

    public StatusUpdateController(IStatusUpdateService service)
    {
        _service = service;
    }

    [HttpGet("shipment/{shipmentId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByShipmentId(int shipmentId)
    {
        var updates = await _service.GetByShipmentIdAsync(shipmentId);
        return Ok(updates);
    }

    [HttpGet("latest/{shipmentId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLatest(int shipmentId)
    {
        var latest = await _service.GetLatestForShipmentAsync(shipmentId);
        return latest == null ? NotFound() : Ok(latest);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Create([FromBody] CreateStatusUpdateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Created("", created);
    }
}