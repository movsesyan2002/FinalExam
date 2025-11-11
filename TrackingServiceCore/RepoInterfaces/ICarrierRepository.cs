using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface ICarrierRepository : IBaseRepository<Carrier>
{
    Task<Carrier?> GetByNameAsync(string name);
}