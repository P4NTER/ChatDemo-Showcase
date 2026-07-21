using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using HttpGateway.Protos;

namespace HttpGateway.Controllers;

[ApiController]
[Route("auth")]
[Tags("Authorization")]
public class AuthGatewayController : ControllerBase
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _authClient;

    public AuthGatewayController(AuthServiceGrpc.AuthServiceGrpcClient authClient)
    {
        _authClient = authClient;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        var grpcRequest = new RegisterRequest
        {
            Email = request.Email,
            Password = request.Password,
            PhoneNumber = request.PhoneNumber ?? string.Empty
        };

        var response = await _authClient.RegisterAsync(grpcRequest);

        if (response.Success)
            return Ok(new { success = true, message = response.Message, userId = response.UserId });

        return BadRequest(new { success = false, message = response.Message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var grpcRequest = new LoginRequest
        {
            Email = request.Email,
            Password = request.Password
        };

        var response = await _authClient.LoginAsync(grpcRequest);

        if (response.Success && !string.IsNullOrEmpty(response.UserId))
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, response.UserId),
                new Claim(ClaimTypes.Email, request.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60),
                IssuedUtc = DateTimeOffset.UtcNow
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return Ok(new 
            { 
                success = true, 
                message = "Login successful", 
                userId = response.UserId 
            });
        }

        return Unauthorized(new { success = false, message = response.Message ?? "Login failed" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { success = true, message = "Logged out successfully" });
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return Unauthorized(new { success = false, message = "Not authorized" });
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { success = false, message = "User ID not found in claims" });
        }

        var grpcRequest = new GetUserByIdRequest
        {
            UserId = userId
        };

        var response = await _authClient.GetUserByIdAsync(grpcRequest);

        return Ok(new 
        { 
            success = true, 
            userId = response.UserId, 
            email = response.Email,
            phoneNumber = response.PhoneNumber
        });
    }

    [HttpPatch("change-email")]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailDto request)
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return Unauthorized(new { success = false, message = "Not authorized" });
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { success = false, message = "User ID not found in claims" });
        }

        var grpcRequest = new ChangeEmailRequest
        {
            UserId = userId,
            NewEmail = request.NewEmail
        };

        var response = await _authClient.ChangeEmailAsync(grpcRequest);

        if (response.Success)
        {
            var identity = User.Identity as ClaimsIdentity;
            var emailClaim = identity?.FindFirst(ClaimTypes.Email);
            if (emailClaim != null && identity != null)
            {
                identity.RemoveClaim(emailClaim);
                identity.AddClaim(new Claim(ClaimTypes.Email, request.NewEmail));
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                User);

            return Ok(new { success = true, message = response.Message });
        }

        return BadRequest(new { success = false, message = response.Message });
    }

    [HttpPatch("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return Unauthorized(new { success = false, message = "Not authorized" });
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { success = false, message = "User ID not found in claims" });
        }

        var grpcRequest = new ChangePasswordRequest
        {
            UserId = userId,
            NewPassword = request.NewPassword
        };

        var response = await _authClient.ChangePasswordAsync(grpcRequest);

        if (response.Success)
        {
            return Ok(new { success = true, message = response.Message });
        }

        return BadRequest(new { success = false, message = response.Message });
    }

    [HttpPatch("change-phone")]
    public async Task<IActionResult> ChangePhone([FromBody] ChangePhoneDto request)
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return Unauthorized(new { success = false, message = "Not authorized" });
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { success = false, message = "User ID not found in claims" });
        }

        var grpcRequest = new ChangePhoneRequest
        {
            UserId = userId,
            NewPhoneNumber = request.NewPhoneNumber
        };

        var response = await _authClient.ChangePhoneAsync(grpcRequest);

        if (response.Success)
        {
            return Ok(new { success = true, message = response.Message });
        }

        return BadRequest(new { success = false, message = response.Message });
    }

    [HttpDelete("delete-user")]
    public async Task<IActionResult> DeleteUser()
    {
        if (!User.Identity?.IsAuthenticated ?? false)
        {
            return Unauthorized(new { success = false, message = "Not authorized" });
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { success = false, message = "User ID not found in claims" });
        }

        var grpcRequest = new DeleteUserRequest
        {
            UserId = userId
        };

        var response = await _authClient.DeleteUserAsync(grpcRequest);

        if (response.Success)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { success = true, message = response.Message });
        }

        return BadRequest(new { success = false, message = response.Message });
    }

    public class RegisterDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ChangeEmailDto
    {
        public string NewEmail { get; set; } = string.Empty;
    }

    public class ChangePasswordDto
    {
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ChangePhoneDto
    {
        public string NewPhoneNumber { get; set; } = string.Empty;
    }
}

