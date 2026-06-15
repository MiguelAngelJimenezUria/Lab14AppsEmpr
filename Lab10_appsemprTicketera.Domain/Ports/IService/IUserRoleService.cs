using Lab10appsempr.Domain.Entities;

namespace Lab10_appsemprTicketera.Domain.Ports.IService;

public interface IUserRoleService
{
    Task<IEnumerable<UserRole>> GetAllAsync();
    Task<UserRole?> GetByIdsAsync(Guid userId, Guid roleId);
    Task AddAsync(UserRole userRole);
    Task DeleteAsync(Guid userId, Guid roleId);
    Task<IEnumerable<UserRole>> GetByUserIdAsync(Guid userId);
}

