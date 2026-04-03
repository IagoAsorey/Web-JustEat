using FastEndpoints;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed record UpdateRestaurantBody(int restaurantId, string? Name, string? Address, int? Stars);

internal sealed class UpdateRestaurant : Endpoint<UpdateRestaurantBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public UpdateRestaurant(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Put("/Restaurant/{restaurantId:int}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateRestaurantBody req, CancellationToken ct)
    {
        var entity = await _db.Restaurants.FindAsync(new object[] { req.restaurantId }, ct);
        if (entity is null)
        {
            await SendAsync(new MessageResponse("Restaurant not found"), 404, cancellation: ct);
            return;
        }

        if (!string.IsNullOrEmpty(req.Name) && req.Name != "string")
            entity.Name = req.Name;

        if (!string.IsNullOrEmpty(req.Address) && req.Address != "string")
            entity.Address = req.Address;

        if (req.Stars.HasValue)
            entity.Stars = req.Stars.Value;

        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("Restaurant modified successfully"), cancellation: ct);
    }
}
