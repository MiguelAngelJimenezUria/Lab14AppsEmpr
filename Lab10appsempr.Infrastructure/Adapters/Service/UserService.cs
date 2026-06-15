using Lab10appsempr.Application.Interfaces;
using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;

namespace Lab10appsempr.Infrastructure.Adapters.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
        => await _userRepository.GetAllAsync();

    public async Task<User?> GetByIdAsync(Guid id)
        => await _userRepository.GetByIdAsync(id);

    public async Task AddAsync(User usuario)
        => await _userRepository.AddAsync(usuario);
}

