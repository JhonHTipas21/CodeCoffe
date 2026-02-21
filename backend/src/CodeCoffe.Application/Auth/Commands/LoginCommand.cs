using CodeCoffe.Domain.Entities;

namespace CodeCoffe.Application.Auth.Commands;

public record LoginCommand(string Username, string Password) : MediatR.IRequest<string>;

public class LoginCommandHandler : MediatR.IRequestHandler<LoginCommand, string>
{
    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Pseudo-logic to simulate Login
        // var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        // if (user == null || !VerifyPassword(request.Password, user.PasswordHash)) throw new UnauthorizedAccessException();
        
        // Generate JWT...
        return "mock_jwt_token_for_user_" + request.Username;
    }
}
