using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Users;

internal sealed record LoginUserBody(string Username, string Password);

internal sealed class LoginUser : Endpoint<LoginUserBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public LoginUser(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/User");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginUserBody req, CancellationToken ct)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == req.Username, ct);

        if (user is null)
        {
            await SendAsync(new MessageResponse("User not found"), 404, cancellation: ct);
            return;
        }

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
        {
            await SendAsync(new MessageResponse("Password incorrect."), 401, cancellation: ct);
            return;
        }

        await SendAsync(new MessageResponse("Log in successfully."), cancellation: ct);
    }
}
