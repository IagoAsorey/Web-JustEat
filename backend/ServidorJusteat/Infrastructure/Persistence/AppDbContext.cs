using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Entities;

namespace ServidorJusteat.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
}
