using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Orders;

internal sealed class GetPedidos : EndpointWithoutRequest<PedidoListResponse>
{
    private readonly AppDbContext _db;

    public GetPedidos(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/Pedidos_Get");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var pedidos = await _db.Pedidos.AsNoTracking().ToListAsync(ct);
        await SendAsync(new PedidoListResponse(pedidos), cancellation: ct);
    }
}
