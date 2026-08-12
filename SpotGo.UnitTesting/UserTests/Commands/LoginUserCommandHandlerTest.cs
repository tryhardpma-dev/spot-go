using Moq;
using FluentAssertions;
using SpotGo.Domain.Users;
using SpotGo.Domain.Users.ValueObjects;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Users.Commands.LoginUser;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.UnitTesting.UserTests.Commands
{
    public sealed class LoginUserCommandHandlerTest
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<IJwtProvider> _jwtProviderMock;

        private readonly LoginUserCommandHandler _handler; //SUT (System Under Test)

        public LoginUserCommandHandlerTest()
        {
            //init mocks

            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _jwtProviderMock = new Mock<IJwtProvider>();

            _handler = new LoginUserCommandHandler(
                _userRepositoryMock.Object,
                _jwtProviderMock.Object,
                _passwordHasherMock.Object
            );
        }

        [Fact]
        public async Task Handle_Should_ReturnLoginUserResponse_WhenCredentialsAreValid()
        {
            // Arrange
            var fullName = FullName.Create("John", "Doe").Value;
            var email = Email.Create("valid@gmail.com").Value;
            var hashedPassword = Password.CreateFromHash("hashedPassword123").Value; 
            var phoneNumber = PhoneNumber.Create("+123456789").Value;
            var region = Region.Create("Main", "city").Value;

            var command = new LoginUserCommand("valid@gmail.com", "validPassword123");

            var user = User.Create(email, hashedPassword);
            string expectedToken = "generated_jwt_token_string";

            _userRepositoryMock
                .Setup(x => x.FindUserByEmailAsync(command.email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user.Value);

            _passwordHasherMock
                .Setup(x => x.Verify(command.password, user.Value.Password.Value))
                .Returns(true);

            _jwtProviderMock
                .Setup(x => x.GenerateToken(user.Value))
                .Returns(expectedToken);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(user.Value.Id);
            result.token.Should().Be(expectedToken);
        }

        [Fact]
        public async Task Handle_Should_ThrowInvalidCredentialsException_When_UserDoesNotExist()
        {
            var command = new LoginUserCommand("unknown@gmail.com", "somePassword");

            _userRepositoryMock
                .Setup(x => x.FindUserByEmailAsync(command.email, It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidCredentialsException>()
                .WithMessage("InvalidCredentials");

            _passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _jwtProviderMock.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_ThrowInvalidCredentialsException_When_PasswordIsIncorrect()
        {
            var fullName = FullName.Create("John", "Doe").Value;
            var email = Email.Create("valid@gmail.com").Value;
            var hashedPassword = Password.CreateFromHash("hashedPassword123").Value;
            var phoneNumber = PhoneNumber.Create("+123456789").Value;
            var region = Region.Create("Main", "city").Value;
            var user = User.Create(email, hashedPassword);
            var command = new LoginUserCommand("valid@gmail.com", "invalidpassword");

            _userRepositoryMock
                .Setup(x => x.FindUserByEmailAsync(command.email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user.Value);

            _passwordHasherMock
                .Setup(x => x.Verify(command.password, user.Value.Password.Value))
                .Returns(false);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);    

            await act.Should().ThrowAsync<InvalidCredentialsException>()
                .WithMessage("InvalidCredentials");

            _jwtProviderMock.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);

        }
    }
}
