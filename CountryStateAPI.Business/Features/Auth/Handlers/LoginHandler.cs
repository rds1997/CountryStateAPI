using CountryStateAPI.Business.Features.Auth.Commands;
using CountryStateAPI.Business.Features.Auth.DTOs;
using CountryStateAPI.Business.Interfaces;
using MediatR;

namespace CountryStateAPI.Business.Features.Auth.Handlers
{
    public class LoginHandler :IRequestHandler<LoginCommand, LoginResponseDto>
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginHandler(
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponseDto> Handle(LoginCommand request,CancellationToken cancellationToken)
        {
            // Dummy Login Validation
            if (request.Username != "admin" ||
                request.Password != "admin")
            {
                throw new Exception("Invalid Credentials");
            }

            var token =_jwtTokenGenerator.GenerateToken(request.Username);

            return new LoginResponseDto
            {
                Token = token
            };
        }
    }
}