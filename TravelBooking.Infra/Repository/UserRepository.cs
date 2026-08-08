using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Include(user => user.Role)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        return await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user =>
                user.UserId == userId);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalizedEmail =
            email.Trim().ToLowerInvariant();

        return await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user =>
                user.Email == normalizedEmail);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public Task UpdateAsync(User user)
    {
        _context.Users.Update(user);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int userId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(user =>
                user.UserId == userId);

        if (user is not null)
        {
            _context.Users.Remove(user);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}