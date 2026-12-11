using CarCare.Domain.Entities;

namespace CarCare.Application.Auth.Interfaces;

public interface IUserWriteStore
{
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}
