using AuthService.Protos;
using AuthService.Services;
using Grpc.Core;

namespace AuthService.GrpcServices;

public class AuthGrpcServiceImpl : AuthServiceGrpc.AuthServiceGrpcBase
{
    private readonly Services.AuthService _authService;
    private readonly ILogger<AuthGrpcServiceImpl> _logger;

    public AuthGrpcServiceImpl(
        Services.AuthService authService,
        ILogger<AuthGrpcServiceImpl> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public override async Task<Protos.RegisterResponse> Register(Protos.RegisterRequest request, ServerCallContext context)
    {
        var registerRequest = new Services.RegisterRequest
        {
            Email = request.Email,
            Password = request.Password,
            PhoneNumber = request.PhoneNumber
        };

        var response = await _authService.RegisterAsync(registerRequest);

        return new Protos.RegisterResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty,
            UserId = response.UserId?.ToString() ?? string.Empty
        };
    }

    public override async Task<Protos.LoginResponse> Login(Protos.LoginRequest request, ServerCallContext context)
    {
        var loginRequest = new Services.LoginRequest
        {
            Email = request.Email,
            Password = request.Password
        };

        var response = await _authService.LogInAsync(loginRequest);

        if (response.Success && response.UserId.HasValue)
        {
            return new Protos.LoginResponse
            {
                Success = true,
                Message = "Login successful.",
                UserId = response.UserId.Value.ToString()
            };
        }

        return new Protos.LoginResponse
        {
            Success = false,
            Message = response.Message ?? "Login failed."
        };
    }

    public override async Task<Protos.GeneralResponse> ChangeEmail(Protos.ChangeEmailRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GeneralResponse
            {
                Success = false,
                Message = "Invalid user ID."
            };
        }

        var changeRequest = new Services.ChangeEmailRequest
        {
            UserId = userId,
            NewEmail = request.NewEmail
        };

        var response = await _authService.ChangeEmailAsync(changeRequest);

        return new Protos.GeneralResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty
        };
    }

    public override async Task<Protos.GeneralResponse> ChangePassword(Protos.ChangePasswordRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GeneralResponse
            {
                Success = false,
                Message = "Invalid user ID."
            };
        }

        var changeRequest = new Services.ChangePasswordRequest
        {
            UserId = userId,
            NewPassword = request.NewPassword
        };

        var response = await _authService.ChangePasswordAsync(changeRequest);

        return new Protos.GeneralResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty
        };
    }

    public override async Task<Protos.GeneralResponse> ChangePhone(Protos.ChangePhoneRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GeneralResponse
            {
                Success = false,
                Message = "Invalid user ID."
            };
        }

        var changeRequest = new Services.ChangePhoneRequest
        {
            UserId = userId,
            NewPhoneNumber = request.NewPhoneNumber
        };

        var response = await _authService.ChangePhoneAsync(changeRequest);

        return new Protos.GeneralResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty
        };
    }

    public override async Task<Protos.GetUserResponse> GetUserById(GetUserByIdRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GetUserResponse
            {
                Success = false,
                Message = "Invalid user ID",
                UserId = string.Empty,
                Email = string.Empty,
                PhoneNumber = string.Empty
            };
        }

        var response = await _authService.GetUserByIdAsync(userId);

        return new Protos.GetUserResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty,
            UserId = response.UserId.ToString() ?? string.Empty,
            Email = response.Email ?? string.Empty,
            PhoneNumber = response.PhoneNumber ?? string.Empty
        };
    }

    public override async Task<Protos.GeneralResponse> DeleteUser(Protos.DeleteUserRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GeneralResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var response = await _authService.DeleteUserAsync(userId);

        return new Protos.GeneralResponse
        {
            Success = response.Success,
            Message = response.Message ?? string.Empty
        };
    }
}
