using Lab10appsempr.Domain.Entities;

namespace Lab10_appsemprTicketera.Domain.Ports.IService;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(Guid id);
    Task AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId);
}

