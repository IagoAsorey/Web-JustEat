using FastEndpoints;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed record DeleteRestaurantBody(int restaurantId);

internal sealed class DeleteRestaurant : Endpoint<DeleteRestaurantBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public DeleteRestaurant(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Delete("/Restaurant/{restaurantId:int}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeleteRestaurantBody req, CancellationToken ct)
    {
        var entity = await _db.Restaurants.FindAsync(new object[] { req.restaurantId }, ct);
        if (entity is null)
        {
            await SendAsync(new MessageResponse("Restaurant not found"), 404, cancellation: ct);
            return;
        }

        _db.Restaurants.Remove(entity);
        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("Restaurant deleted successfully"), cancellation: ct);
    }
}
