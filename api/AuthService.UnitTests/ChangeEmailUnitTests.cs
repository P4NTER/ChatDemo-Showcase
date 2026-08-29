using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;

namespace AuthService.UnitTests
{
    public class ChangeEmailUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public ChangeEmailUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task ChangeEmailAsync_EmailIsValid_ShouldReturnSuccess()
        {
            var userId = Guid.NewGuid();
            var newEmail = "new@example.com";
            _repoMock.Setup(r => r.UpdateEmailAsync(userId, newEmail)).ReturnsAsync(true);

            var result = await _sut.ChangeEmailAsync(new ChangeEmailRequest { UserId = userId, NewEmail = newEmail });

            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task ChangeEmailAsync_EmailAlreadyExists_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newEmail = "taken@example.com";
            _repoMock.Setup(r => r.UpdateEmailAsync(userId, newEmail)).ThrowsAsync(new InvalidOperationException("Email already exists"));

            var result = await _sut.ChangeEmailAsync(new ChangeEmailRequest { UserId = userId, NewEmail = newEmail });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Email already exists.");
        }

        [Fact]
        public async Task ChangeEmailAsync_EmailIsMissing_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newEmail = "";
            _repoMock.Setup(r => r.UpdateEmailAsync(userId, newEmail)).ThrowsAsync(new ArgumentException("Email is required"));

            var result = await _sut.ChangeEmailAsync(new ChangeEmailRequest { UserId = userId, NewEmail = newEmail });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("New email is required.");
        }
    }
}
