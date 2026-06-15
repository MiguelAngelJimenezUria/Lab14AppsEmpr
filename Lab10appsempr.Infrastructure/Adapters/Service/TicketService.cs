using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;

namespace Lab10appsempr.Infrastructure.Adapters.Service;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
        => await _ticketRepository.GetAllAsync();

    public async Task<Ticket?> GetByIdAsync(Guid id)
        => await _ticketRepository.GetByIdAsync(id);

    public async Task AddAsync(Ticket ticket)
        => await _ticketRepository.AddAsync(ticket);

    public async Task UpdateAsync(Ticket ticket)
        => await _ticketRepository.UpdateAsync(ticket);

    public async Task DeleteAsync(Guid id)
        => await _ticketRepository.DeleteAsync(id);

    public async Task<IEnumerable<Ticket>> GetByUserIdAsync(Guid userId)
        => await _ticketRepository.GetByUserIdAsync(userId);
}

