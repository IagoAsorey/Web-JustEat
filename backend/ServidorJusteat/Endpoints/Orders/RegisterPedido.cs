using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Orders;

internal sealed record RegisterPedidoBody(Pedido Pedido);

internal sealed class RegisterPedido : Endpoint<RegisterPedidoBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public RegisterPedido(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Pedido_Register");
        AllowAnonymous();
        Validator<RegisterPedidoValidator>();
    }

    public override async Task HandleAsync(RegisterPedidoBody req, CancellationToken ct)
    {
        var p = req.Pedido;

        var restaurantExists = await _db.Restaurants.AnyAsync(r => r.Id == p.RestaurantId, ct);
        if (!restaurantExists)
        {
            await SendAsync(new MessageResponse("Restaurant not found"), 404, cancellation: ct);
            return;
        }

        var menuExists = await _db.Menus.AnyAsync(
            m => m.RestaurantId == p.RestaurantId && m.DishNumber == p.DishNumber, ct);
        if (!menuExists)
        {
            await SendAsync(new MessageResponse("Dish not found in the specified restaurant"), 404, cancellation: ct);
            return;
        }

        var userExists = await _db.Users.AnyAsync(u => u.Username == p.Username, ct);
        if (!userExists)
        {
            await SendAsync(new MessageResponse("User not found"), 404, cancellation: ct);
            return;
        }

        _db.Pedidos.Add(p);
        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("Order registered successfully"), cancellation: ct);
    }
}

internal sealed class RegisterPedidoValidator : Validator<RegisterPedidoBody>
{
    public RegisterPedidoValidator()
    {
        RuleFor(x => x.Pedido.RestaurantId).GreaterThan(0);
        RuleFor(x => x.Pedido.DishNumber).GreaterThan(0);
        RuleFor(x => x.Pedido.Username).NotEmpty();
        RuleFor(x => x.Pedido.Price).GreaterThan(0);
    }
}
