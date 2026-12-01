using WebAPI.Model.Entities;

namespace WebAPI.Service
{
    public interface IAuthService
    {
        //Task<LoginResponse> LoginAsync(LoginRequest loginRequest);
        Task<Login> LoginAsync(Login login);
    }
}
