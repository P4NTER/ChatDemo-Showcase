using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;

namespace AuthService.IntegrationTests;

public class ChangePasswordGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public ChangePasswordGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task ChangePassword_ShouldAllowLoginWithNewPassword()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "changepw@example.com",
            Password = "OldPassword1!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();

        var changeRequest = new ChangePasswordRequest
        {
            UserId = registerResponse.UserId,
            NewPassword = "NewPassword2!"
        };

        var changeResponse = await _client.ChangePasswordAsync(changeRequest, cancellationToken: CancellationToken.None);

        changeResponse.Success.Should().BeTrue();
        changeResponse.Message.Should().Be("Password updated successfully.");

        var loginResponse = await _client.LoginAsync(new LoginRequest { Email = registerRequest.Email, Password = changeRequest.NewPassword }, cancellationToken: CancellationToken.None);
        loginResponse.Success.Should().BeTrue();
        loginResponse.UserId.Should().Be(registerResponse.UserId);
    }
}
