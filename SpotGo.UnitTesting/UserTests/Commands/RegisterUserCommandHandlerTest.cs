using FluentAssertions;
using Moq;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Profiles;
using SpotGo.Application.Users.Commands.RegisterUser;
using SpotGo.Domain.Users;
using SpotGo.Domain.Users.ValueObjects;


namespace SpotGo.UnitTesting.UserTests.Commands
{
    public sealed class RegisterUserCommandHandlerTest
    {

        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IPasswordHasher> _mockPasswordHasher;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IProfileRepository> _mockProfileRepository;

        private readonly RegisterUserCommandHandler _handler;

        public RegisterUserCommandHandlerTest()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockPasswordHasher = new Mock<IPasswordHasher>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockProfileRepository = new Mock<IProfileRepository>();

            _handler = new RegisterUserCommandHandler(
                _mockPasswordHasher.Object,
                _mockUserRepository.Object,
                _mockProfileRepository.Object,
                _mockUnitOfWork.Object  
            );

        }

        [Fact]
        public async Task Handle_Should_ReturnId_When_RequestIsValid()
        {
            var command = new RegisterUserCommand
            (
                "John",
                "Doe",
                "example@gmail.com",
                "Password123!",
                "+1234567890",
                "New York",
                "USA"
            );

            _mockUserRepository.Setup(u => u.IsEmailUniqueAsync(command.email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            _mockPasswordHasher.Setup(p => p.Hash(It.IsAny<Password>())).Returns("hashedPassword");

            var res = await _handler.Handle(command, CancellationToken.None);

            res.Should().NotBeEmpty();

            _mockUserRepository.Verify(u => u.AddUserAsync(It.Is<User>(u => u.Email.Value == command.email), It.IsAny<CancellationToken>()), Times.Once);

            _mockProfileRepository.Verify(p => p.AddProfileAsync(It.IsAny<Profile>(), It.IsAny<CancellationToken>()), Times.Once);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }


        [Fact]
        public async Task Handle_Should_ThrowEmailAlreeadyInUseException_When_EmailIsTaken()
        {
            var command = new RegisterUserCommand
            (
                "John",
                "Doe",
                "taken@gmail.com",
                "Password123!",
                "1234567890",
                "New York",
                "USA"
            );

            _mockUserRepository.Setup(u => u.IsEmailUniqueAsync(command.email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<EmailAlreadyInUseException>();

            _mockPasswordHasher.Verify(p => p.Hash(It.IsAny<Password>()), Times.Never);
            _mockUserRepository.Verify(u => u.AddUserAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

    }
}
