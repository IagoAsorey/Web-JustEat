using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed class GetRestaurant : EndpointWithoutRequest<Restaurant>
{
    private readonly AppDbContext _db;

    public GetRestaurant(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/Restaurant/{restaurantId:int}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var restaurantId = Route<int>("restaurantId");
        var restaurant = await _db.Restaurants.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == restaurantId, ct);

        if (restaurant is null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendAsync(restaurant, cancellation: ct);
    }
}
