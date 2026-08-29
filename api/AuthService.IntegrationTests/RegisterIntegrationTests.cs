using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;

namespace AuthService.IntegrationTests;

public class RegisterGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public RegisterGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task Register_CredentialsAreValid_ShouldReturnSuccess()
    {
        var request = new RegisterRequest
        {
            Email = "integration@example.com",
            Password = "StrongPassword123!"
        };

        var response = await _client.RegisterAsync(request, cancellationToken: CancellationToken.None);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("User registered successfully.");
        response.UserId.Should().NotBeNullOrEmpty();

        var getUserResponse = await _client.GetUserByIdAsync(new GetUserByIdRequest { UserId = response.UserId }, cancellationToken: CancellationToken.None);

        getUserResponse.Success.Should().BeTrue();
        getUserResponse.Message.Should().Be("User retrieved successfully.");
        getUserResponse.UserId.Should().Be(response.UserId);
        getUserResponse.Email.Should().Be(request.Email);
    }

    [Fact]
    public async System.Threading.Tasks.Task Register_EmailAlreadyExists_ShouldReturnFailure()
    {
        var email = "duplicate@example.com";
        var req1 = new RegisterRequest { Email = email, Password = "Password1!" };
        var res1 = await _client.RegisterAsync(req1, cancellationToken: CancellationToken.None);
        res1.Success.Should().BeTrue();

        var req2 = new RegisterRequest { Email = email, Password = "Password1!" };
        var res2 = await _client.RegisterAsync(req2, cancellationToken: CancellationToken.None);
        res2.Success.Should().BeFalse();
        res2.Message.Should().Contain("Email already exists");
    }
}
