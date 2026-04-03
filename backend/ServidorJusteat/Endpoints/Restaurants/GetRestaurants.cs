using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed class GetRestaurants : EndpointWithoutRequest<RestaurantListResponse>
{
    private readonly AppDbContext _db;

    public GetRestaurants(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/Restaurant");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var restaurants = await _db.Restaurants.AsNoTracking().ToListAsync(ct);
        await SendAsync(new RestaurantListResponse(restaurants), cancellation: ct);
    }
}
