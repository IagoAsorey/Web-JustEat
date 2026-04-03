using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed record SearchRestaurantsBody(string RestaurantName);

/// <summary>Busca restaurantes cuyo nombre contiene el texto indicado.</summary>
internal sealed class SearchRestaurants : Endpoint<SearchRestaurantsBody, RestaurantListResponse>
{
    private readonly AppDbContext _db;

    public SearchRestaurants(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Restaurant");
        AllowAnonymous();
    }

    public override async Task HandleAsync(SearchRestaurantsBody req, CancellationToken ct)
    {
        var term = (req.RestaurantName ?? "").Trim();
        if (term.Length == 0)
        {
            var all = await _db.Restaurants.AsNoTracking().ToListAsync(ct);
            await SendAsync(new RestaurantListResponse(all), cancellation: ct);
            return;
        }

        var list = await _db.Restaurants.AsNoTracking()
            .Where(r => r.Name.Contains(term))
            .ToListAsync(ct);

        await SendAsync(new RestaurantListResponse(list), cancellation: ct);
    }
}
