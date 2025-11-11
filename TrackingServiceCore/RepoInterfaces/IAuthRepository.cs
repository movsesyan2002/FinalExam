using TrackingServiceCore.Models;

namespace TrackingServiceCore.RepoInterfaces;

public interface IAuthRepository
{
    Task<User?> RegisterAsync(User user, string password);
    Task<User?> LoginAsync(string email, string password);
    Task<bool> UserExistsAsync(string email);
}