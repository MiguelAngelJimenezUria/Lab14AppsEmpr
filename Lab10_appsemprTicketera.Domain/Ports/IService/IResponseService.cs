using Lab10appsempr.Domain.Entities;

namespace Lab10_appsemprTicketera.Domain.Ports.IService;

public interface IResponseService
{
    Task<IEnumerable<Response>> GetAllAsync();
    Task<Response?> GetByIdAsync(Guid id);
    Task AddAsync(Response response);
    Task UpdateAsync(Response response);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Response>> GetByTicketIdAsync(Guid ticketId);
}

