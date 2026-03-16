using MediatR;
using AuthService.Api.Responses;

namespace AuthService.Api.Commands
{
    public class LoginCommand : IRequest<LoginResponse>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}