using CarCare.Domain.Entities;

namespace CarCare.Application.Auth.Interfaces;

public interface IUserReadStore
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
