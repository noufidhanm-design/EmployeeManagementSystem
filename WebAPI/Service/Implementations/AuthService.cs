using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Model.Entities;
namespace WebAPI.Service.Implementations
{
    public class AuthService:IAuthService
    {
        private readonly HrmsDbContext _context;

        public AuthService(HrmsDbContext context)
        {
            _context = context;
        }
        public async Task<Login> LoginAsync(Login login)
        {
            var user = await _context.tbl_User
                .FirstOrDefaultAsync(x =>
                    x.UserName == login.UserName);

            if (user == null)
            {
                return null;
            }
            if (user.Password != login.Password)
            {
                return null;
            }
            // Password checking will be added here

            return new Login
            {
                UserName = user.UserName,
                Password = user.Password,
              
            };
        }
    }
}
