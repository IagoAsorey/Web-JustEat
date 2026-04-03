using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServidorJusteat.Entities;

public class Menu
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int RestaurantId { get; set; }

    public int DishNumber { get; set; }
    public required string Name { get; set; }
    public int Price { get; set; }
}
