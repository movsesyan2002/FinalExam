using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IWarehouseRepository : IBaseRepository<Warehouse>
{
    Task<Warehouse?> GetByCodeAsync(string code);
}