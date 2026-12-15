
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Model.DTO;
using WebAPI.Model.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebAPI.Service.Implementations
{
    public class AuthService : IAuthService
    {
        //private readonly HrmsDbContext _context;
        //private readonly IPasswordHasher<User> _passwordHasher;



        private readonly HrmsDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            HrmsDbContext context,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }
        //public AuthService(
        //    HrmsDbContext context,
        //    IPasswordHasher<User> passwordHasher)
        //{
        //    _context = context;
        //    _passwordHasher = passwordHasher;
        //}

        //public async Task<bool> LoginAsync(LoginDTO login)
        //{
        //    // Step 1: Find the user by username
        //    var user = await _context.tbl_User
        //        .FirstOrDefaultAsync(x => x.UserName == login.UserName);

        //    // Step 2: Check whether the user exists
        //    if (user == null)
        //    {
        //        return false;
        //    }

        //    // Step 3: Verify the entered password
        //    var result = _passwordHasher.VerifyHashedPassword(
        //        user,
        //        user.PasswordHash,
        //        login.Password
        //    );

        //    // Step 4: Check password result
        //    if (result == PasswordVerificationResult.Failed)
        //    {
        //        return false;
        //    }

        //    // Step 5: Login successful
        //    return true;
        //}
        public async Task<string?> LoginAsync(LoginDTO loginDTO)
        {
            var user = await _context.tbl_User
                .FirstOrDefaultAsync(x => x.UserName == loginDTO.UserName);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginDTO.Password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            return GenerateToken(user);
        }
        private string GenerateToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(jwtSettings["ExpiryInMinutes"])
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<bool> RegisterAsyn(RegisterDTO registerDTO)
        {
            //check existing user
            var existingUser = await _context.tbl_User.AnyAsync(x => x.UserName == registerDTO.Username);
            if (existingUser)
                return false;
            var existingEmail = await _context.tbl_User.AnyAsync(x => x.Email == registerDTO.Email);
            if (existingEmail)
                return false;
            //check password confirmation
            if (registerDTO.Password != registerDTO.ConfirmPassword)
                return false;
            //create user object
            var user = new User
            {
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                UserName = registerDTO.Username,
                PasswordHash = registerDTO.Password
            };
            user.PasswordHash = _passwordHasher.HashPassword(
    user,
    registerDTO.Password
);
            //save changes
            _context.tbl_User.Add(user);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
