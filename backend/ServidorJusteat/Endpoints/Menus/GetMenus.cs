using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Menus;

internal sealed class GetMenus : EndpointWithoutRequest<MenuListResponse>
{
    private readonly AppDbContext _db;

    public GetMenus(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/Menu/{restaurantId:int}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var restaurantId = Route<int>("restaurantId");
        var menus = await _db.Menus.AsNoTracking()
            .Where(m => m.RestaurantId == restaurantId)
            .ToListAsync(ct);

        await SendAsync(new MenuListResponse(menus), cancellation: ct);
    }
}
