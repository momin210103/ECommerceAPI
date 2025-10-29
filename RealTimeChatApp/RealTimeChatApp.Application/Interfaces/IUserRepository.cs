using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(string id);
        Task AddAsync(User user);
    }
}
