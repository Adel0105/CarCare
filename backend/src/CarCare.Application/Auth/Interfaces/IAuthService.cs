namespace CarCare.Application.Auth.Interfaces;

public interface IAuthService
{
    Task<UserDto?> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);

    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}

