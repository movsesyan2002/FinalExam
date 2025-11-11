using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.Shipment;

namespace TrackingServiceApplication.Services;

public class ShipmentService : IShipmentService
{
    private readonly IShipmentRepository _repo;
    private readonly IMapper _mapper;

    public ShipmentService(IShipmentRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ShipmentDto>> FilterAsync(
        string? status = null,
        string? destinationCountry = null,
        int? carrierId = null,
        int page = 1,
        int pageSize = 20)
    {
        var shipments = await _repo.FilterAsync(status, destinationCountry, carrierId, page, pageSize);
        return _mapper.Map<IEnumerable<ShipmentDto>>(shipments);
    }
    public async Task<IEnumerable<ShipmentDto>> GetAllAsync()
    {
        var shipments = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<ShipmentDto>>(shipments);
    }

    public async Task<ShipmentDto?> GetByIdAsync(int id)
    {
        var shipment = await _repo.GetByIdAsync(id);
        return shipment == null ? null : _mapper.Map<ShipmentDto>(shipment);
    }

    public async Task<ShipmentDto?> GetByTrackingNumberAsync(string trackingNumber)
    {
        var shipment = await _repo.GetByTrackingNumberAsync(trackingNumber);
        return shipment == null ? null : _mapper.Map<ShipmentDto>(shipment);
    }

    public async Task<ShipmentDto> CreateAsync(CreateShipmentDto dto)
    {
        var entity = _mapper.Map<Shipment>(dto);
        await _repo.CreateAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<ShipmentDto>(entity);
    }

    public async Task UpdateAsync(int id, UpdateShipmentDto dto)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Shipment not found");

        _mapper.Map(dto, entity);
        await _repo.UpdateAsync(entity);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Shipment not found");

        await _repo.DeleteAsync(entity);
        await _repo.SaveChangesAsync();
    }
}