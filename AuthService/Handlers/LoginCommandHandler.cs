using MediatR;
using AuthService.Api.Commands;
using AuthService.Api.Responses;

namespace AuthService.Handlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        public Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            if (request.Username == "admin" && request.Password == "123")
            {
                return Task.FromResult(new LoginResponse
                {
                    Token = "fake-jwt-token-123456",
                    Username = request.Username,
                    Message = "Đăng nhập thành công"
                });
            }

            return Task.FromResult(new LoginResponse
            {
                Token = string.Empty,
                Username = request.Username,
                Message = "Sai tài khoản hoặc mật khẩu"
            });
        }
    }
}