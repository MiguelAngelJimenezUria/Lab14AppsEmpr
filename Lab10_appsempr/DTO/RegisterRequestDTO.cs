using System.ComponentModel.DataAnnotations;

namespace Lab10_appsempr.DTO;

public class RegisterRequestDTO
{
    [Required(ErrorMessage = "El username es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El username debe tener entre 3 y 100 caracteres")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
    public string Password { get; set; } = null!;
}