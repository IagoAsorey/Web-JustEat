using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Orders;

internal sealed record CheckPedidoBody(int RestaurantId, int DishNumber, string Username);

internal sealed class CheckPedido : Endpoint<CheckPedidoBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public CheckPedido(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/Pedido_Check");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CheckPedidoBody req, CancellationToken ct)
    {
        var exists = await _db.Pedidos.AsNoTracking()
            .AnyAsync(p =>
                p.RestaurantId == req.RestaurantId
                && p.DishNumber == req.DishNumber
                && p.Username == req.Username, ct);

        if (exists)
            await SendAsync(new MessageResponse("Order found"), cancellation: ct);
        else
            await SendAsync(new MessageResponse("Order not found"), 404, cancellation: ct);
    }
}
