using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10appsempr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Infrastructure.Adapters.Repository;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
        => await _context.Users.ToListAsync();

    public async Task<User?> GetByIdAsync(Guid id)
        => await _context.Users.FindAsync(id);

    public async Task AddAsync(User usuario)
    {
        await _context.Users.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }
}