using Lab10appsempr.Domain.Entities;

namespace Lab10_appsemprTicketera.Domain.Ports.IService;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task AddAsync(User usuario);
}