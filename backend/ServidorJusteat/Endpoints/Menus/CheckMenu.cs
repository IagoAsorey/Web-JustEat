using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Menus;

internal sealed record CheckMenuBody(int RestaurantId, int DishNumber);

internal sealed class CheckMenu : Endpoint<CheckMenuBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public CheckMenu(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Menu");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CheckMenuBody req, CancellationToken ct)
    {
        var exists = await _db.Menus.AsNoTracking()
            .AnyAsync(m => m.RestaurantId == req.RestaurantId && m.DishNumber == req.DishNumber, ct);

        var msg = exists ? "Menu found" : "Menu not found";
        var status = exists ? 200 : 404;
        await SendAsync(new MessageResponse(msg), status, cancellation: ct);
    }
}
