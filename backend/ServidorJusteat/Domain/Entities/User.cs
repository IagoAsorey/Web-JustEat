using System.ComponentModel.DataAnnotations;

namespace ServidorJusteat.Entities;

public class User
{
    [Key]
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
}
