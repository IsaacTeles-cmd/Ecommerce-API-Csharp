using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Infrastructure.Persistence.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        => await _context.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
}