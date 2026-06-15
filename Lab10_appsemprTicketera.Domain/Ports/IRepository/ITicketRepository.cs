using Lab10appsempr.Domain.Entities;

namespace Lab10appsempr.Application.Interfaces;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(Guid id);
    Task AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId);
}

