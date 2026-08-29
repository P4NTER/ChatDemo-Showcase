using AuthService.Repositories;

namespace AuthService.Services
{
    public class RegisterRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Guid? UserId { get; set; }
    }

    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Guid? UserId { get; set; }
    }

    public class ChangeEmailRequest
    {
        public Guid UserId { get; set; }
        public string? NewEmail { get; set; }
    }

    public class ChangePasswordRequest
    {
        public Guid UserId { get; set; }
        public string? NewPassword { get; set; }
    }

    public class ChangePhoneRequest
    {
        public Guid UserId { get; set; }
        public string? NewPhoneNumber { get; set; }
    }

    public class GeneralResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }

    public class GetUserResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Guid? UserId { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class AuthService
    {
        private readonly IAuthRepository _repository;

        public AuthService(IAuthRepository repository)
        {
            _repository = repository;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.Email) || string.IsNullOrWhiteSpace(request?.Password))
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        Message = "Email and password are required."
                    };
                }

                if (request.Password.Length < 6)
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        Message = "Password must be at least 6 characters long."
                    };
                }

                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var userId = await _repository.CreateUserAsync(request.Email, passwordHash, request.PhoneNumber);

                if (userId == null)
                {
                    return new RegisterResponse
                    {
                        Success = false,
                        Message = "Failed to create user."
                    };
                }

                return new RegisterResponse
                {
                    Success = true,
                    Message = "User registered successfully.",
                    UserId = userId
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Email already exists."))
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = ex.Message
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Phone number already exists."))
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = "Phone number already exists."
                };
            }
            catch (Exception ex)
            {
                return new RegisterResponse
                {
                    Success = false,
                    Message = $"Registration error: {ex.Message}"
                };
            }
        }

        public async Task<LoginResponse> LogInAsync(LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.Email) || string.IsNullOrWhiteSpace(request?.Password))
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Email and password are required."
                    };
                }

                var user = await _repository.GetUserByEmailAsync(request.Email);

                if (user == null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid email or password."
                    };
                }

                var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

                if (!isValidPassword)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid email or password."
                    };
                }

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful.",
                    UserId = user.Id
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"Login error: {ex.Message}"
                };
            }
        }

        public async Task<GeneralResponse> ChangeEmailAsync(ChangeEmailRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.NewEmail))
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "New email is required."
                };
            }

            try
            {
                var updated = await _repository.UpdateEmailAsync(request.UserId, request.NewEmail);
                return new GeneralResponse
                {
                    Success = updated,
                    Message = updated ? "Email updated successfully." : "Failed to update email."
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Email already exists"))
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "Email already exists."
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = $"Error updating email: {ex.Message}"
                };
            }
        }

        public async Task<GeneralResponse> ChangePasswordAsync(ChangePasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.NewPassword))
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "New password is required."
                };
            }

            if (request.NewPassword.Length < 6)
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "Password must be at least 6 characters long."
                };
            }

            try
            {
                var updated = await _repository.UpdatePasswordAsync(request.UserId, request.NewPassword);
                return new GeneralResponse
                {
                    Success = updated,
                    Message = updated ? "Password updated successfully." : "Failed to update password."
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = $"Error updating password: {ex.Message}"
                };
            }
        }

        public async Task<GeneralResponse> ChangePhoneAsync(ChangePhoneRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.NewPhoneNumber))
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "New phone number is required."
                };
            }

            try
            {
                var updated = await _repository.UpdatePhoneNumberAsync(request.UserId, request.NewPhoneNumber);
                return new GeneralResponse
                {
                    Success = updated,
                    Message = updated ? "Phone number updated successfully." : "Failed to update phone number."
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Phone number already exists"))
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = "Phone number already exists."
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = $"Error updating phone: {ex.Message}"
                };
            }
        }

        public async Task<GetUserResponse> GetUserByIdAsync(Guid userId)
        {
            try
            {
                var user = await _repository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return new GetUserResponse
                    {
                        Success = false,
                        Message = "User not found."
                    };
                }

                return new GetUserResponse
                {
                    Success = true,
                    Message = "User retrieved successfully.",
                    UserId = userId,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                return new GetUserResponse
                {
                    Success = false,
                    Message = $"Error retrieving user: {ex.Message}"
                };
            }
        }

        public async Task<GeneralResponse> DeleteUserAsync(Guid userId)
        {
            try
            {
                var deleted = await _repository.DeleteUserAsync(userId);
                return new GeneralResponse
                {
                    Success = deleted,
                    Message = deleted ? "User deleted successfully." : "User not found."
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponse
                {
                    Success = false,
                    Message = $"Error deleting user: {ex.Message}"
                };
            }
        }
    }
}
