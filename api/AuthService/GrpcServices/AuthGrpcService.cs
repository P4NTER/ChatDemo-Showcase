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
            Message = response.Message ?? "",
            UserId = response.UserId?.ToString() ?? ""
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
                Message = "Login successful",
                UserId = response.UserId.Value.ToString()
            };
        }

        return new Protos.LoginResponse
        {
            Success = false,
            Message = response.Message ?? "Login failed"
        };
    }

    public override async Task<Protos.ChangeFieldResponse> ChangeEmail(Protos.ChangeEmailRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.ChangeFieldResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var changeRequest = new Services.ChangeEmailRequest
        {
            NewEmail = request.NewEmail
        };

        var response = await _authService.ChangeEmailAsync(changeRequest, userId);

        return new Protos.ChangeFieldResponse
        {
            Success = response.Success,
            Message = response.Message ?? ""
        };
    }

    public override async Task<Protos.ChangeFieldResponse> ChangePassword(Protos.ChangePasswordRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.ChangeFieldResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var changeRequest = new Services.ChangePasswordRequest
        {
            NewPassword = request.NewPassword
        };

        var response = await _authService.ChangePasswordAsync(changeRequest, userId);

        return new Protos.ChangeFieldResponse
        {
            Success = response.Success,
            Message = response.Message ?? ""
        };
    }

    public override async Task<Protos.ChangeFieldResponse> ChangePhone(Protos.ChangePhoneRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.ChangeFieldResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var changeRequest = new Services.ChangePhoneRequest
        {
            NewPhoneNumber = request.NewPhoneNumber
        };

        var response = await _authService.ChangePhoneAsync(changeRequest, userId);

        return new Protos.ChangeFieldResponse
        {
            Success = response.Success,
            Message = response.Message ?? ""
        };
    }

    public override async Task<Protos.GetUserResponse> GetUserById(GetUserByIdRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.GetUserResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var response = await _authService.GetUserByIdAsync(userId);

        return new Protos.GetUserResponse
        {
            Success = response.Success,
            Message = response.Message ?? "",
            UserId = response.UserId,
            Email = response.Email,
            PhoneNumber = response.PhoneNumber
        };
    }

    public override async Task<Protos.ChangeFieldResponse> DeleteUser(Protos.DeleteUserRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return new Protos.ChangeFieldResponse
            {
                Success = false,
                Message = "Invalid user ID"
            };
        }

        var response = await _authService.DeleteUserAsync(userId);

        return new Protos.ChangeFieldResponse
        {
            Success = response.Success,
            Message = response.Message ?? ""
        };
    }
}
