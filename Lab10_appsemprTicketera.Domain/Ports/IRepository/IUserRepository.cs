using Lab10appsempr.Domain.Entities;

namespace Lab10appsempr.Application.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();

    Task<User?> GetByIdAsync(Guid id);

    Task AddAsync(User usuario);
}