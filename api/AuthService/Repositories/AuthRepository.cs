using Microsoft.EntityFrameworkCore;
using AuthService.Data;
using AuthService.Models;

namespace AuthService.Repositories
{
    public class AuthRepository
    {
        private readonly AuthDbContext _dbContext;

        public AuthRepository(AuthDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Creates a new user in the database with email and password hash
        /// </summary>
        public async Task<Guid?> CreateUserAsync(string email, string password, string? phoneNumber = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            try
            {
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
                var userId = Guid.NewGuid();
                if (phoneNumber == string.Empty)
                {
                    phoneNumber = null;
                }

                var userCredentials = new UserCredentials
                {
                    Id = userId,
                    Email = email,
                    PasswordHash = passwordHash,
                    PhoneNumber = phoneNumber
                };

                _dbContext.UserCredentials.Add(userCredentials);
                await _dbContext.SaveChangesAsync();
                return userId;
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("23505") ?? false)
            {
                if (ex.InnerException?.Message.Contains("phone_number") ?? false)
                    throw new InvalidOperationException(ex.InnerException?.Message, ex);
                else
                    throw new InvalidOperationException("Email already exists.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        /// <summary>
        /// Retrieves user credentials by email
        /// </summary>
        public async Task<UserCredentials?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            try
            {
                return await _dbContext.UserCredentials
                    .FirstOrDefaultAsync(u => u.Email == email);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving user.", ex);
            }
        }

        /// <summary>
        /// Retrieves user credentials by user ID
        /// </summary>
        public async Task<UserCredentials?> GetUserByIdAsync(Guid userId)
        {
            try
            {
                return await _dbContext.UserCredentials
                    .FirstOrDefaultAsync(u => u.Id == userId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error retrieving user.", ex);
            }
        }

        /// <summary>
        /// Verifies a password against the stored password hash
        /// </summary>
        public async Task<bool> VerifyPasswordAsync(string email, string password)
        {
            var user = await GetUserByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        /// <summary>
        /// Updates user's phone number
        /// </summary>
        public async Task<bool> UpdatePhoneNumberAsync(Guid userId, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return false;
            }

            try
            {
                var user = await _dbContext.UserCredentials.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                user.PhoneNumber = phoneNumber;
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("23505") ?? false)
            {
                throw new InvalidOperationException("Phone number already exists.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error updating phone number.", ex);
            }
        }

        /// <summary>
        /// Updates user's password hash
        /// </summary>
        public async Task<bool> UpdatePasswordAsync(Guid userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            try
            {
                var user = await _dbContext.UserCredentials.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                user.PasswordHash = passwordHash;
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error updating password.", ex);
            }
        }

        /// <summary>
        /// Deletes a user from the database
        /// </summary>
        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            try
            {
                var user = await _dbContext.UserCredentials.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                _dbContext.UserCredentials.Remove(user);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error deleting user.", ex);
            }
        }

        /// <summary>
        /// Updates user's email
        /// </summary>
        public async Task<bool> UpdateEmailAsync(Guid userId, string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail))
            {
                return false;
            }

            try
            {
                var user = await _dbContext.UserCredentials.FindAsync(userId);
                if (user == null)
                {
                    return false;
                }

                user.Email = newEmail;
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("23505") ?? false)
            {
                throw new InvalidOperationException("Email already exists.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error updating email.", ex);
            }
        }
    }
}
