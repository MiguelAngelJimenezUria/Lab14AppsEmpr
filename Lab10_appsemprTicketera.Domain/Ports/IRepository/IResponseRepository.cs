using Lab10appsempr.Domain.Entities;

namespace Lab10appsempr.Application.Interfaces;

public interface IResponseRepository
{
    Task<IEnumerable<Response>> GetAllAsync();
    Task<Response?> GetByIdAsync(Guid id);
    Task AddAsync(Response response);
    Task UpdateAsync(Response response);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Response>> GetByTicketIdAsync(Guid ticketId);
}

