using Carter;

namespace CodeCoffe.Api.Modules;

public class AuthModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/login", Login);
        group.MapPost("/register", Register);
    }

    private static IResult Login()
    {
        // TODO: Implement MediatR Login Command
        return Results.Ok("Login placeholder");
    }

    private static IResult Register()
    {
        // TODO: Implement MediatR Register Command
        return Results.Ok("Register placeholder");
    }
}
