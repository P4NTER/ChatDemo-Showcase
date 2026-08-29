using AuthService.Models;

namespace AuthService.Repositories
{
    public interface IAuthRepository
    {
        Task<Guid?> CreateUserAsync(string email, string passwordHash, string? phoneNumber = null);
        Task<UserCredentials?> GetUserByEmailAsync(string email);
        Task<UserCredentials?> GetUserByIdAsync(Guid userId);
        Task<bool> UpdatePhoneNumberAsync(Guid userId, string phoneNumber);
        Task<bool> UpdatePasswordAsync(Guid userId, string newPasswordHash);
        Task<bool> DeleteUserAsync(Guid userId);
        Task<bool> UpdateEmailAsync(Guid userId, string newEmail);
    }
}