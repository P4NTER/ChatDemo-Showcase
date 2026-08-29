using AuthService.Protos;
using FluentAssertions;
using Grpc.Net.Client;
using System.Threading;
using Xunit;

namespace AuthService.IntegrationTests;

public class ChangePhoneGrpcIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly AuthServiceGrpc.AuthServiceGrpcClient _client;

    public ChangePhoneGrpcIntegrationTests(CustomWebApplicationFactory factory)
    {
        var httpClient = factory.CreateDefaultClient();
        var channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new AuthServiceGrpc.AuthServiceGrpcClient(channel);
    }

    [Fact]
    public async System.Threading.Tasks.Task ChangePhone_ShouldUpdatePhoneNumber()
    {
        var registerRequest = new RegisterRequest
        {
            Email = "phone-integration@example.com",
            Password = "StrongPassword123!"
        };

        var registerResponse = await _client.RegisterAsync(registerRequest, cancellationToken: CancellationToken.None);
        registerResponse.Success.Should().BeTrue();

        var changeRequest = new ChangePhoneRequest
        {
            UserId = registerResponse.UserId,
            NewPhoneNumber = "+48123456789"
        };

        var changeResponse = await _client.ChangePhoneAsync(changeRequest, cancellationToken: CancellationToken.None);

        changeResponse.Success.Should().BeTrue();
        changeResponse.Message.Should().Be("Phone number updated successfully.");

        var getResponse = await _client.GetUserByIdAsync(new GetUserByIdRequest { UserId = registerResponse.UserId }, cancellationToken: CancellationToken.None);
        getResponse.Success.Should().BeTrue();
        getResponse.PhoneNumber.Should().Be("+48123456789");
    }

    [Fact]
    public async System.Threading.Tasks.Task ChangePhone_PhoneNumberAlreadyExists_ShouldReturnConflict()
    {
        var request1 = new RegisterRequest { Email = "phone-dup1@example.com", Password = "Password1!" };
        var request2 = new RegisterRequest { Email = "phone-dup2@example.com", Password = "Password2!" };

        var r1 = await _client.RegisterAsync(request1, cancellationToken: CancellationToken.None);

        r1.Success.Should().BeTrue();

        var r2 = await _client.RegisterAsync(request2, cancellationToken: CancellationToken.None);

        r2.Success.Should().BeTrue();

        var setPhone1 = await _client.ChangePhoneAsync(new ChangePhoneRequest { UserId = r1.UserId, NewPhoneNumber = "+48000000001" }, cancellationToken: CancellationToken.None);

        setPhone1.Success.Should().BeTrue();

        var setPhone2 = await _client.ChangePhoneAsync(new ChangePhoneRequest { UserId = r2.UserId, NewPhoneNumber = "+48000000001" }, cancellationToken: CancellationToken.None);

        setPhone2.Success.Should().BeFalse();
        setPhone2.Message.Should().Contain("Phone number already exists");
    }
}
