using WebAPI.Model.DTO;
using WebAPI.Model.Entities;

namespace WebAPI.Service
{
    public interface IAuthService
    {
        //Task<LoginResponse> LoginAsync(LoginRequest loginRequest);
      
        Task<bool> RegisterAsyn(RegisterDTO registerDTO);
        Task<string?> LoginAsync(LoginDTO login);
    }
}





