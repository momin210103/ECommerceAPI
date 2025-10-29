using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
