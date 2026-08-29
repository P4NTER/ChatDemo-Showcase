using AuthService.Models;
using AuthService.Repositories;
using AuthService.Services;
using FluentAssertions;
using Moq;
using System;
using Xunit;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace AuthService.UnitTests
{
    public class LoginUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public LoginUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task LogInAsync_CredentialsAreValid_ShouldReturnSuccess()
        {
            var email = "user@example.com";
            var password = "Pass1234!";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            var userId = Guid.NewGuid();
            var user = new UserCredentials { Id = userId, Email = email, PasswordHash = passwordHash, PhoneNumber = null };
            _repoMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(user);

            var result = await _sut.LogInAsync(new LoginRequest { Email = email, Password = password });

            result.Success.Should().BeTrue();
            result.UserId.Should().Be(userId);
        }

        [Fact]
        public async Task LogInAsync_PasswordIsInvalid_ShouldReturnFailure()
        {
            var email = "user@example.com";
            var password = "WrongPass";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Pass1234!");
            var userId = Guid.NewGuid();
            var user = new UserCredentials { Id = userId, Email = email, PasswordHash = passwordHash, PhoneNumber = null };
            _repoMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(user);

            var result = await _sut.LogInAsync(new LoginRequest { Email = email, Password = password });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Invalid email or password.");
        }

        [Fact]
        public async Task LogInAsync_CredentialsAreMissing_ShouldReturnFailure()
        {
            var result = await _sut.LogInAsync(new LoginRequest { Email = "", Password = "" });
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Email and password are required.");
        }

        [Fact]
        public async Task LogInAsync_UserNotFound_ShouldReturnFailure()
        {
            var email = "nonexistent@example.com";
            var password = "Pass1234!";
            _repoMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync((UserCredentials?)null);

            var result = await _sut.LogInAsync(new LoginRequest { Email = email, Password = password });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Invalid email or password.");
            result.UserId.Should().BeNull();
        }
    }
}
