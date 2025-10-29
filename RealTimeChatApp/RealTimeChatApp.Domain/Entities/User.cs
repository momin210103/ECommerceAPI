

namespace RealTimeChatApp.Domain.Entities
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!; // store hashed password
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
