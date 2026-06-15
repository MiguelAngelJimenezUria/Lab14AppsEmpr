using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;

namespace Lab10appsempr.Infrastructure.Adapters.Service;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRoleRepository _userRoleRepository;

    public UserRoleService(IUserRoleRepository userRoleRepository)
    {
        _userRoleRepository = userRoleRepository;
    }

    public async Task<IEnumerable<UserRole>> GetAllAsync()
        => await _userRoleRepository.GetAllAsync();

    public async Task<UserRole?> GetByIdsAsync(Guid userId, Guid roleId)
        => await _userRoleRepository.GetByIdsAsync(userId, roleId);

    public async Task AddAsync(UserRole userRole)
        => await _userRoleRepository.AddAsync(userRole);

    public async Task DeleteAsync(Guid userId, Guid roleId)
        => await _userRoleRepository.DeleteAsync(userId, roleId);

    public async Task<IEnumerable<UserRole>> GetByUserIdAsync(Guid userId)
        => await _userRoleRepository.GetByUserIdAsync(userId);
}

