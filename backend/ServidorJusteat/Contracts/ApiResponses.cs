using ServidorJusteat.Entities;

namespace ServidorJusteat.Contracts;

public record MessageResponse(string Message);

public record RestaurantListResponse(IReadOnlyList<Restaurant> Restaurants);

public record MenuListResponse(IReadOnlyList<Menu> Menus);

public record PedidoListResponse(IReadOnlyList<Pedido> Pedidos);
