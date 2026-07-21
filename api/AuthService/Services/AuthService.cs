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
        public string NewEmail { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ChangePhoneRequest
    {
        public string NewPhoneNumber { get; set; } = string.Empty;
    }

    public class ChangeFieldResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }

    public class GetUserResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class AuthService
    {
        private readonly AuthRepository _repository;

        public AuthService(AuthRepository repository)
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

                var userId = await _repository.CreateUserAsync(request.Email, request.Password, request.PhoneNumber);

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

                var isValidPassword = await _repository.VerifyPasswordAsync(request.Email, request.Password);

                if (!isValidPassword)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid email or password."
                    };
                }

                var user = await _repository.GetUserByEmailAsync(request.Email);

                if (user == null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "User not found."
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

        public async Task<ChangeFieldResponse> ChangeEmailAsync(ChangeEmailRequest request, Guid userId)
        {
            try
            {
                var updated = await _repository.UpdateEmailAsync(userId, request.NewEmail);
                return new ChangeFieldResponse
                {
                    Success = updated,
                    Message = updated ? "Email updated successfully." : "Failed to update email."
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Email already exists"))
            {
                return new ChangeFieldResponse
                {
                    Success = false,
                    Message = "Email already exists."
                };
            }
            catch (Exception ex)
            {
                return new ChangeFieldResponse
                {
                    Success = false,
                    Message = $"Error updating email: {ex.Message}"
                };
            }
        }

        public async Task<ChangeFieldResponse> ChangePasswordAsync(ChangePasswordRequest request, Guid userId)
        {
            try
            {
                var updated = await _repository.UpdatePasswordAsync(userId, request.NewPassword);
                return new ChangeFieldResponse
                {
                    Success = updated,
                    Message = updated ? "Password updated successfully." : "Failed to update password."
                };
            }
            catch (Exception ex)
            {
                return new ChangeFieldResponse
                {
                    Success = false,
                    Message = $"Error updating password: {ex.Message}"
                };
            }
        }

        public async Task<ChangeFieldResponse> ChangePhoneAsync(ChangePhoneRequest request, Guid userId)
        {
            try
            {
                var updated = await _repository.UpdatePhoneNumberAsync(userId, request.NewPhoneNumber);
                return new ChangeFieldResponse
                {
                    Success = updated,
                    Message = updated ? "Phone number updated successfully." : "Failed to update phone number."
                };
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Phone number already exists"))
            {
                return new ChangeFieldResponse
                {
                    Success = false,
                    Message = "Phone number already exists."
                };
            }
            catch (Exception ex)
            {
                return new ChangeFieldResponse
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
                    UserId = user.Id.ToString(),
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

        public async Task<ChangeFieldResponse> DeleteUserAsync(Guid userId)
        {
            try
            {
                var deleted = await _repository.DeleteUserAsync(userId);
                return new ChangeFieldResponse
                {
                    Success = deleted,
                    Message = deleted ? "User deleted successfully." : "Failed to delete user."
                };
            }
            catch (Exception ex)
            {
                return new ChangeFieldResponse
                {
                    Success = false,
                    Message = $"Error deleting user: {ex.Message}"
                };
            }
        }
    }
}
