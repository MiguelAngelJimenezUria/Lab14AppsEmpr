using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10appsempr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Infrastructure.Adapters.Repository;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly AppDbContext _context;

    public UserRoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserRole>> GetAllAsync()
        => await _context.UserRoles.Include(ur => ur.User).Include(ur => ur.Role).ToListAsync();

    public async Task<UserRole?> GetByIdsAsync(Guid userId, Guid roleId)
        => await _context.UserRoles.FindAsync(userId, roleId);

    public async Task AddAsync(UserRole userRole)
    {
        await _context.UserRoles.AddAsync(userRole);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid userId, Guid roleId)
    {
        var userRole = await _context.UserRoles.FindAsync(userId, roleId);
        if (userRole is not null)
        {
            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<UserRole>> GetByUserIdAsync(Guid userId)
        => await _context.UserRoles.Include(ur => ur.Role)
            .Where(ur => ur.UserId == userId).ToListAsync();
}

