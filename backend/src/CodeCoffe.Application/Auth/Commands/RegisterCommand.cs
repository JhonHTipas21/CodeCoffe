using CodeCoffe.Application.Common.Interfaces;
using CodeCoffe.Domain.Entities;
using MediatR;

namespace CodeCoffe.Application.Auth.Commands;

public record RegisterCommand(string Username, string Email, string Password) : IRequest<Guid>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
{
    private readonly ICodeCoffeDbContext _context;

    public RegisterCommandHandler(ICodeCoffeDbContext _context)
    {
        this._context = _context;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Note: Password hashing should use BCrypt or similar, simplified for initial scaffold
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = "hashed_" + request.Password // TODO: Real hashing
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
