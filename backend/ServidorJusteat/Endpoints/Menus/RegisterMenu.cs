using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Menus;

internal sealed record RegisterMenuBody(Menu Menu);

internal sealed class RegisterMenu : Endpoint<RegisterMenuBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public RegisterMenu(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Menu_Register");
        AllowAnonymous();
        Validator<RegisterMenuValidator>();
    }

    public override async Task HandleAsync(RegisterMenuBody req, CancellationToken ct)
    {
        var restaurantExists = await _db.Restaurants.AnyAsync(r => r.Id == req.Menu.RestaurantId, ct);
        if (!restaurantExists)
        {
            await SendAsync(new MessageResponse("Restaurant not found"), 404, cancellation: ct);
            return;
        }

        var maxDish = await _db.Menus
            .Where(m => m.RestaurantId == req.Menu.RestaurantId)
            .MaxAsync(m => (int?)m.DishNumber, ct) ?? 0;

        req.Menu.DishNumber = maxDish + 1;

        _db.Menus.Add(req.Menu);
        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("Menu registered"), cancellation: ct);
    }
}

internal sealed class RegisterMenuValidator : Validator<RegisterMenuBody>
{
    public RegisterMenuValidator()
    {
        RuleFor(x => x.Menu.Name)
            .NotEmpty()
            .NotEqual("hola");

        RuleFor(x => x.Menu.Price)
            .GreaterThan(0);
    }
}
