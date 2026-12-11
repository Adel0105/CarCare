using CarCare.Application.Auth.Interfaces;
using CarCare.Domain.Entities;
using CarCare.Infrastructure.Persistence;

namespace CarCare.Infrastructure.Auth;

public class UserWriteStore(CarCareDbContext dbContext) : IUserWriteStore
{
    private readonly CarCareDbContext _dbContext = dbContext;

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
