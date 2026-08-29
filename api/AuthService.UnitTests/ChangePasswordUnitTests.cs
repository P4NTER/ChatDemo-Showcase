using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;

namespace AuthService.UnitTests
{
    public class ChangePasswordUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public ChangePasswordUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task ChangePasswordAsync_PasswordIsValid_ShouldReturnSuccess()
        {
            var userId = Guid.NewGuid();
            var newPassword = "NewPass123!";
            _repoMock.Setup(r => r.UpdatePasswordAsync(userId, newPassword)).ReturnsAsync(true);

            var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest { UserId = userId, NewPassword = newPassword });
            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task ChangePasswordAsync_ShortPassword_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newPassword = "short";
            _repoMock.Setup(r => r.UpdatePasswordAsync(userId, newPassword)).ReturnsAsync(false);

            var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest { UserId = userId, NewPassword = newPassword });
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Password must be at least 6 characters long.");
        }

        [Fact]
        public async Task ChangePasswordAsync_EmptyPassword_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newPassword = "";

            var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest { UserId = userId, NewPassword = newPassword });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("New password is required.");
            _repoMock.Verify(r => r.UpdatePasswordAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        }
    }
}
