using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;
using AuthService.Models;

namespace AuthService.UnitTests
{
    public class GetUserUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public GetUserUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task GetUserByIdAsync_UserExists_ShouldReturnUser()
        {
            var userId = Guid.NewGuid();
            var user = new UserCredentials { Id = userId, Email = "found@example.com", PasswordHash = "h", PhoneNumber = "123" };
            _repoMock.Setup(r => r.GetUserByIdAsync(userId)).ReturnsAsync(user);

            var result = await _sut.GetUserByIdAsync(userId);
            result.Success.Should().BeTrue();
            result.Email.Should().Be(user.Email);
            result.UserId.Should().Be(user.Id.ToString());
        }

        [Fact]
        public async Task GetUserByIdAsync_NonexistentUser_ShouldReturnNotFound()
        {
            var userId = Guid.NewGuid();
            _repoMock.Setup(r => r.GetUserByIdAsync(userId)).ReturnsAsync((UserCredentials?)null);

            var result = await _sut.GetUserByIdAsync(userId);
            result.Success.Should().BeFalse();
            result.Message.Should().Be("User not found.");
        }
    }
}
