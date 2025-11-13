using Microsoft.AspNetCore.Identity;
using NewsApp.Application.DTOs;
using NewsApp.Domain.Entities;

namespace NewsApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterDto dto);
        Task<SignInResult> LoginAsync(LoginDto dto);
        Task LogoutAsync();
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<bool> IsUserInRoleAsync(ApplicationUser user, string role);

    }
}