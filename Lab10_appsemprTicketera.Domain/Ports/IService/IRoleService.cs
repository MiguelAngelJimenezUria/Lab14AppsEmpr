using Lab10appsempr.Domain.Entities;

namespace Lab10_appsemprTicketera.Domain.Ports.IService;

public interface IRoleService
{
    Task<IEnumerable<Role>> GetAllAsync();
    Task<Role?> GetByIdAsync(Guid id);
    Task AddAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(Guid id);
}

