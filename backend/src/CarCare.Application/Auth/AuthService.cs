using CarCare.Application.Auth.Interfaces;
using CarCare.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CarCare.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IUserReadStore _userReadStore;
    private readonly IUserWriteStore _userWriteStore;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(
        IUserReadStore userReadStore,
        IUserWriteStore userWriteStore,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userReadStore = userReadStore;
        _userWriteStore = userWriteStore;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<UserDto?> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();

        var existing = await _userReadStore.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            return null;
        }

        var user = new User
        {
            Email = email,
            CreatedAt = DateTime.UtcNow,
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _userWriteStore.AddAsync(user, cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
        };
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();

        var user = await _userReadStore.GetByEmailAsync(email, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var (token, expiration) = _jwtTokenGenerator.CreateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            Expiration = expiration,
            Email = user.Email,
        };
    }
}
