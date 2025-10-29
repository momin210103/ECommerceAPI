

using Microsoft.EntityFrameworkCore;
using RealTimeChatApp.Application.Interfaces;
using RealTimeChatApp.Domain.Entities;
using RealTimeChatApp.Infrastructure.Data;

namespace RealTimeChatApp.Infrastructure.Repositories
{
    
    public class UserRepository: IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email); 
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _context.Users.FindAsync(id);
        }
    }
}
