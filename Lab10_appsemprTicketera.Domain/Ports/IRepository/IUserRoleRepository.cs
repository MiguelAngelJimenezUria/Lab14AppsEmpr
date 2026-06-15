using Lab10appsempr.Domain.Entities;

namespace Lab10appsempr.Application.Interfaces;

public interface IUserRoleRepository
{
    Task<IEnumerable<UserRole>> GetAllAsync();
    Task<UserRole?> GetByIdsAsync(Guid userId, Guid roleId);
    Task AddAsync(UserRole userRole);
    Task DeleteAsync(Guid userId, Guid roleId);
    Task<IEnumerable<UserRole>> GetByUserIdAsync(Guid userId);
}

