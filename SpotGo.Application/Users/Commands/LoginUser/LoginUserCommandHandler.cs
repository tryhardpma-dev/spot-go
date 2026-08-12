using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Users;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Application.Users.Commands.LoginUser
{
    public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtProvider _jwtProvider;
        private readonly IPasswordHasher _passwordHasher;

        public LoginUserCommandHandler(
            IUserRepository userRepository,
            IJwtProvider jwtProvider,
            IPasswordHasher passwordHasher
            )
        { 
            _userRepository = userRepository;
            _jwtProvider = jwtProvider;
            _passwordHasher = passwordHasher;
        }

        public async Task<LoginUserResponse> Handle(LoginUserCommand request, CancellationToken ct)
        {
            User? user = await _userRepository.FindUserByEmailAsync(request.email, ct);

            if (user == null) throw new InvalidCredentialsException("Invalid email or password");

            bool validPassword = _passwordHasher.Verify(request.password, user.Password.Value);

            if (!validPassword) throw new InvalidCredentialsException("Invalid email or password");

            string token = _jwtProvider.GenerateToken(user);

            return new LoginUserResponse(user.Id, token);
        }
    }
}
