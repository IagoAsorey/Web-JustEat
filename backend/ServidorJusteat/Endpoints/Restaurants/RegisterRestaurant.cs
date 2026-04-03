using FastEndpoints;
using FluentValidation;
using ServidorJusteat.Contracts;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Restaurants;

internal sealed record RestaurantBody(Restaurant Restaurant);

internal sealed class RegisterRestaurant : Endpoint<RestaurantBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public RegisterRestaurant(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Restaurant_Register");
        AllowAnonymous();
        Validator<RestaurantBodyValidator>();
    }

    public override async Task HandleAsync(RestaurantBody req, CancellationToken ct)
    {
        _db.Restaurants.Add(req.Restaurant);
        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("Registered restaurant"), cancellation: ct);
    }
}

internal sealed class RestaurantBodyValidator : Validator<RestaurantBody>
{
    public RestaurantBodyValidator()
    {
        RuleFor(x => x.Restaurant.Name)
            .NotEmpty()
            .NotEqual("hola");

        RuleFor(x => x.Restaurant.Address)
            .NotEmpty()
            .NotEqual("hola");

        RuleFor(x => x.Restaurant.Stars)
            .InclusiveBetween(0, 5);
    }
}
