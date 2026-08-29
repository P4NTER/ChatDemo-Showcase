using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;

namespace AuthService.UnitTests
{
    public class DeleteUserUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public DeleteUserUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task DeleteUserAsync_UserExists_ShouldReturnSuccess()
        {
            var userId = Guid.NewGuid();
            _repoMock.Setup(r => r.DeleteUserAsync(userId)).ReturnsAsync(true);

            var result = await _sut.DeleteUserAsync(userId);
            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteUserAsync_NonexistentUser_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            _repoMock.Setup(r => r.DeleteUserAsync(userId)).ReturnsAsync(false);

            var result = await _sut.DeleteUserAsync(userId);
            result.Success.Should().BeFalse();
        }
    }
}
