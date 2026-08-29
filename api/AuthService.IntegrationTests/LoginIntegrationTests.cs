using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;

namespace AuthService.IntegrationTests;

public class LoginGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public LoginGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task Login_CredentialsAreValid_ShouldReturnSuccess()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "login-integration@example.com",
            Password = "StrongPassword123!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();
        registerResponse.UserId.Should().NotBeNullOrEmpty();

        var loginRequest = new LoginRequest
        {
            Email = registerRequest.Email,
            Password = registerRequest.Password
        };

        var loginResponse = await _client.LoginAsync(loginRequest, cancellationToken: CancellationToken.None);

        loginResponse.Success.Should().BeTrue();
        loginResponse.Message.Should().Be("Login successful.");
        loginResponse.UserId.Should().Be(registerResponse.UserId);
    }

    [Fact]
    public async System.Threading.Tasks.Task Login_WrongPassword_ShouldReturnFailure()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "login-wrongpw@example.com",
            Password = "CorrectPassword1!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();

        var loginResponse = await _client.LoginAsync(new LoginRequest { Email = registerRequest.Email, Password = "WrongPassword" }, cancellationToken: CancellationToken.None);
        loginResponse.Success.Should().BeFalse();
        loginResponse.Message.Should().Be("Invalid email or password.");
    }

    [Fact]
    public async System.Threading.Tasks.Task Login_NonexistentEmail_ShouldReturnFailure()
    {
        var loginResponse = await _client.LoginAsync(new LoginRequest { Email = "no-such@example.com", Password = "Whatever1!" }, cancellationToken: CancellationToken.None);
        loginResponse.Success.Should().BeFalse();
        loginResponse.Message.Should().Be("Invalid email or password.");
    }
}
