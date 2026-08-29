using System;
using FluentAssertions;
using Moq;
using Xunit;
using AuthService.Services;
using AuthService.Repositories;

namespace AuthService.UnitTests
{
    public class RegisterUnitTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly AuthService.Services.AuthService _sut;

        public RegisterUnitTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _sut = new AuthService.Services.AuthService(_repoMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_CredentialsAreValid_ShouldReturnSuccess()
        {
            var email = "test@example.com";
            var password = "SecurePassword123!";
            _repoMock.Setup(r => r.CreateUserAsync(email, It.IsAny<string>(), null))
                .ReturnsAsync(Guid.NewGuid());

            var result = await _sut.RegisterAsync(new RegisterRequest { Email = email, Password = password });

            result.Success.Should().BeTrue();
            _repoMock.Verify(r => r.CreateUserAsync(email, It.IsAny<string>(), null), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_EmailAlreadyExists_ShouldReturnFailure()
        {
            var email = "existing@example.com";
            var password = "SomePassword!";
            _repoMock.Setup(r => r.CreateUserAsync(email, It.IsAny<string>(), null))
                .ThrowsAsync(new InvalidOperationException("Email already exists."));

            var result = await _sut.RegisterAsync(new RegisterRequest { Email = email, Password = password });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Email already exists.");
            _repoMock.Verify(r => r.CreateUserAsync(email, It.IsAny<string>(), null), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_CredentialsAreMissing_ShouldReturnFailure()
        {
            var request = new RegisterRequest { Email = "", Password = "" };

            var result = await _sut.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Email and password are required.");
            _repoMock.Verify(r => r.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), null), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_PasswordTooShort_ShouldReturnFailure()
        {
            var request = new RegisterRequest { Email = "test@example.com", Password = "short" };

            var result = await _sut.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Password must be at least 6 characters long.");
            _repoMock.Verify(r => r.CreateUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_PasswordExactlyMinimumLength_ShouldReturnSuccess()
        {
            var email = "test@example.com";
            var password = "Pass1!";
            _repoMock.Setup(r => r.CreateUserAsync(email, It.IsAny<string>(), null))
                .ReturnsAsync(Guid.NewGuid());

            var result = await _sut.RegisterAsync(new RegisterRequest { Email = email, Password = password });

            result.Success.Should().BeTrue();
            _repoMock.Verify(r => r.CreateUserAsync(email, It.IsAny<string>(), null), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_RegisterWithPhoneNumber_ShouldReturnSuccess()
        {
            var email = "test@example.com";
            var password = "SecurePassword123!";
            var phoneNumber = "+1234567890";
            var userId = Guid.NewGuid();
            _repoMock.Setup(r => r.CreateUserAsync(email, It.IsAny<string>(), phoneNumber))
                .ReturnsAsync(userId);

            var result = await _sut.RegisterAsync(new RegisterRequest { Email = email, Password = password, PhoneNumber = phoneNumber });

            result.Success.Should().BeTrue();
            result.UserId.Should().Be(userId);
            _repoMock.Verify(r => r.CreateUserAsync(email, It.IsAny<string>(), phoneNumber), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_PhoneNumberAlreadyExists_ShouldReturnFailure()
        {
            var email = "test@example.com";
            var password = "SecurePassword123!";
            var phoneNumber = "+1234567890";
            _repoMock.Setup(r => r.CreateUserAsync(email, It.IsAny<string>(), phoneNumber))
                .ThrowsAsync(new InvalidOperationException("Phone number already exists."));

            var result = await _sut.RegisterAsync(new RegisterRequest { Email = email, Password = password, PhoneNumber = phoneNumber });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Phone number already exists.");
            _repoMock.Verify(r => r.CreateUserAsync(email, It.IsAny<string>(), phoneNumber), Times.Once);
        }
    }
}
