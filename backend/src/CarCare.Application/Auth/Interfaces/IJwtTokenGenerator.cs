using CarCare.Domain.Entities;

namespace CarCare.Application.Auth.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime Expiration) CreateToken(User user);
}
