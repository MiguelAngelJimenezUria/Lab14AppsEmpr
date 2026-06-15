using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10appsempr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Infrastructure.Adapters.Repository;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
        => await _context.Tickets.Include(t => t.User).ToListAsync();

    public async Task<Ticket?> GetByIdAsync(Guid id)
        => await _context.Tickets.Include(t => t.User).FirstOrDefaultAsync(t => t.TicketId == id);

    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is not null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId)
        => await _context.Tickets.Where(t => t.UserId == userId).ToListAsync();
}

