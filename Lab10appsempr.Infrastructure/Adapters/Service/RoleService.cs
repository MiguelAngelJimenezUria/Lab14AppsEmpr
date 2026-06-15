using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;

namespace Lab10appsempr.Infrastructure.Adapters.Service;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
        => await _roleRepository.GetAllAsync();

    public async Task<Role?> GetByIdAsync(Guid id)
        => await _roleRepository.GetByIdAsync(id);

    public async Task AddAsync(Role role)
        => await _roleRepository.AddAsync(role);

    public async Task UpdateAsync(Role role)
        => await _roleRepository.UpdateAsync(role);

    public async Task DeleteAsync(Guid id)
        => await _roleRepository.DeleteAsync(id);
}

