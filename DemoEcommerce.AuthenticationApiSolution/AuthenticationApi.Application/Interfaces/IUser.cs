

using AuthenticationApi.Application.DTOs;
using eCommerce.SharedLibrary.Response;

namespace AuthenticationApi.Application.Interfaces
{
    public interface IUser
    {
        Task<ServiceResponse> Register(AppUserDTO appUserDTO);
        Task<ServiceResponse> Login(LoginDTO loginDTO);
        Task<GetUserDTO> GetUser(int userId);
       
    }
}
