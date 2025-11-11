using TrackingServiceShared.Dtos.Auth;

namespace TrackingServiceApplication.ServiceInterfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);

}