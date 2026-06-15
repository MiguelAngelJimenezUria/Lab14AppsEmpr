using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10appsempr.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Infrastructure.Adapters.Repository;

public class ResponseRepository : IResponseRepository
{
    private readonly AppDbContext _context;

    public ResponseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Response>> GetAllAsync()
        => await _context.Responses.Include(r => r.Responder).Include(r => r.Ticket).ToListAsync();

    public async Task<Response?> GetByIdAsync(Guid id)
        => await _context.Responses.Include(r => r.Responder).Include(r => r.Ticket)
            .FirstOrDefaultAsync(r => r.ResponseId == id);

    public async Task AddAsync(Response response)
    {
        await _context.Responses.AddAsync(response);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Response response)
    {
        _context.Responses.Update(response);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _context.Responses.FindAsync(id);
        if (response is not null)
        {
            _context.Responses.Remove(response);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Response>> GetByTicketIdAsync(Guid ticketId)
        => await _context.Responses.Where(r => r.TicketId == ticketId).ToListAsync();
}

