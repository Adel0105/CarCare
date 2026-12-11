using CarCare.Application.Auth.Interfaces;
using CarCare.Domain.Entities;
using CarCare.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CarCare.Infrastructure.Auth;

public class UserReadStore(CarCareDbContext dbContext) : IUserReadStore
{
    private readonly CarCareDbContext _dbContext = dbContext;

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }
}
