using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;

namespace AuthService.IntegrationTests;

public class ChangeEmailGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public ChangeEmailGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task ChangeEmail_ShouldUpdateEmail()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "old-email@example.com",
            Password = "StrongPassword123!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();

        var changeRequest = new ChangeEmailRequest
        {
            UserId = registerResponse.UserId,
            NewEmail = "new-email@example.com"
        };

        var changeResponse = await _client.ChangeEmailAsync(changeRequest, cancellationToken: CancellationToken.None);

        changeResponse.Success.Should().BeTrue();
        changeResponse.Message.Should().Be("Email updated successfully.");

        var getResponse = await _client.GetUserByIdAsync(new GetUserByIdRequest { UserId = registerResponse.UserId }, cancellationToken: CancellationToken.None);
        getResponse.Success.Should().BeTrue();
        getResponse.Email.Should().Be("new-email@example.com");
    }

    [Fact]
    public async System.Threading.Tasks.Task ChangeEmail_EmailAlreadyExists_ShouldReturnFailure()
    {
        var registerRequest1 = new RegisterRequest { Email = "duplicate1@example.com", Password = "Initial1!" };
        var registerResponse1 = await _client.RegisterAsync(registerRequest1, cancellationToken: CancellationToken.None);
        registerResponse1.Success.Should().BeTrue();

        var registerRequest2 = new RegisterRequest { Email = "duplicate2@example.com", Password = "Initial2!" };
        var registerResponse2 = await _client.RegisterAsync(registerRequest2, cancellationToken: CancellationToken.None);
        registerResponse2.Success.Should().BeTrue();

        var changeResponse = await _client.ChangeEmailAsync(new ChangeEmailRequest { UserId = registerResponse1.UserId, NewEmail = registerRequest2.Email }, cancellationToken: CancellationToken.None);
        changeResponse.Success.Should().BeFalse();
        changeResponse.Message.Should().Be("Email already exists.");
    }
}
