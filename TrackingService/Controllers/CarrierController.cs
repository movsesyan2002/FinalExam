using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceShared.Dtos.Carrier;

namespace TrackingService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class CarrierController : ControllerBase
{
    private readonly ICarrierService _service;

    public CarrierController(ICarrierService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var carrier = await _service.GetByIdAsync(id);
        return carrier == null ? NotFound() : Ok(carrier);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCarrierDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCarrierDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}