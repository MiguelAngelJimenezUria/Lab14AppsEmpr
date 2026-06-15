using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10appsempr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Infrastructure.Adapters.Repository;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;

    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
        => await _context.Roles.ToListAsync();

    public async Task<Role?> GetByIdAsync(Guid id)
        => await _context.Roles.FindAsync(id);

    public async Task AddAsync(Role role)
    {
        await _context.Roles.AddAsync(role);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Role role)
    {
        _context.Roles.Update(role);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role is not null)
        {
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
        }
    }
}

