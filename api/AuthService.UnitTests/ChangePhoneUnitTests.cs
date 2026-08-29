using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;

namespace AuthService.UnitTests
{
    public class ChangePhoneUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public ChangePhoneUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task ChangePhoneAsync_PhoneNumberIsValid_ShouldReturnSuccess()
        {
            var userId = Guid.NewGuid();
            var newPhone = "+48123123123";
            _repoMock.Setup(r => r.UpdatePhoneNumberAsync(userId, newPhone)).ReturnsAsync(true);

            var result = await _sut.ChangePhoneAsync(new ChangePhoneRequest { UserId = userId, NewPhoneNumber = newPhone });
            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task ChangePhoneAsync_PhoneNumberAlreadyExists_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newPhone = "+48123123123";
            _repoMock.Setup(r => r.UpdatePhoneNumberAsync(userId, newPhone)).ThrowsAsync(new InvalidOperationException("Phone number already exists."));

            var result = await _sut.ChangePhoneAsync(new ChangePhoneRequest { UserId = userId, NewPhoneNumber = newPhone });
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Phone number already exists.");
        }

        [Fact]
        public async Task ChangePhoneAsync_EmptyPhoneNumber_ShouldReturnFailure()
        {
            var userId = Guid.NewGuid();
            var newPhone = "";

            var result = await _sut.ChangePhoneAsync(new ChangePhoneRequest { UserId = userId, NewPhoneNumber = newPhone });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("New phone number is required.");
            _repoMock.Verify(r => r.UpdatePhoneNumberAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        }
    }
}
