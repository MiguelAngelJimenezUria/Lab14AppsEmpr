using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;

namespace Lab10appsempr.Infrastructure.Adapters.Service;

public class ResponseService : IResponseService
{
    private readonly IResponseRepository _responseRepository;

    public ResponseService(IResponseRepository responseRepository)
    {
        _responseRepository = responseRepository;
    }

    public async Task<IEnumerable<Response>> GetAllAsync()
        => await _responseRepository.GetAllAsync();

    public async Task<Response?> GetByIdAsync(Guid id)
        => await _responseRepository.GetByIdAsync(id);

    public async Task AddAsync(Response response)
        => await _responseRepository.AddAsync(response);

    public async Task UpdateAsync(Response response)
        => await _responseRepository.UpdateAsync(response);

    public async Task DeleteAsync(Guid id)
        => await _responseRepository.DeleteAsync(id);

    public async Task<IEnumerable<Response>> GetByTicketIdAsync(Guid ticketId)
        => await _responseRepository.GetByTicketIdAsync(ticketId);
}

