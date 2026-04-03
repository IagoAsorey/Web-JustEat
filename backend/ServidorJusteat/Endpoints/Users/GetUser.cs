using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Users;

internal sealed class GetUser : EndpointWithoutRequest<User>
{
    private readonly AppDbContext _db;

    public GetUser(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/User/{username}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var username = Route<string>("username");
        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username, ct);

        if (user is null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendAsync(user, cancellation: ct);
    }
}
