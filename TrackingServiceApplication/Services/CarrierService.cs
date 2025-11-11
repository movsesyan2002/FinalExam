using AutoMapper;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.Carrier;

namespace TrackingServiceApplication.Services;

public class CarrierService : ICarrierService
{
    private readonly ICarrierRepository _repo;
    private readonly IMapper _mapper;

    public CarrierService(ICarrierRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CarrierDto>> GetAllAsync()
    {
        var carriers = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<CarrierDto>>(carriers);
    }

    public async Task<CarrierDto?> GetByIdAsync(int id)
    {
        var carrier = await _repo.GetByIdAsync(id);
        return _mapper.Map<CarrierDto?>(carrier);
    }

    public async Task<CarrierDto?> GetByNameAsync(string name)
    {
        var carrier = await _repo.GetByNameAsync(name);
        return _mapper.Map<CarrierDto?>(carrier);
    }

    public async Task<CarrierDto> CreateAsync(CreateCarrierDto dto)
    {
        var entity = _mapper.Map<Carrier>(dto);
        await _repo.CreateAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<CarrierDto>(entity);
    }

    public async Task UpdateAsync(int id, CreateCarrierDto dto)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Carrier not found");

        _mapper.Map(dto, entity);
        await _repo.UpdateAsync(entity);
        await _repo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
                     ?? throw new KeyNotFoundException("Carrier not found");
        await _repo.DeleteAsync(entity);
        await _repo.SaveChangesAsync();
    }
}