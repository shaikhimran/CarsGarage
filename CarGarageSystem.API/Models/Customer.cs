using System.ComponentModel.DataAnnotations;

namespace CarGarageSystem.API.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(15)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string VehicleRegistration { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string CarMake { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string CarModel { get; set; } = string.Empty;

    [Required]
    public int CarYear { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
