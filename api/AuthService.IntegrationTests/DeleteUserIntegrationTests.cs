using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;


namespace AuthService.IntegrationTests;

public class DeleteUserGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public DeleteUserGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteUser_UserFound_ShouldRemoveUser()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "delete-integration@example.com",
            Password = "StrongPassword123!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();

        var deleteResponse = await _client.DeleteUserAsync(new DeleteUserRequest { UserId = registerResponse.UserId }, cancellationToken: CancellationToken.None);
        deleteResponse.Success.Should().BeTrue();
        deleteResponse.Message.Should().Be("User deleted successfully.");

        var getResponse = await _client.GetUserByIdAsync(new GetUserByIdRequest { UserId = registerResponse.UserId }, cancellationToken: CancellationToken.None);
        getResponse.Success.Should().BeFalse();
        getResponse.Message.Should().Be("User not found.");
    }
}
