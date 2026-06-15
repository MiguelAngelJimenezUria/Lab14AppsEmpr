using System.ComponentModel.DataAnnotations;

namespace Lab10_appsempr.DTO;

public class LoginRequestDTO
{
    [Required(ErrorMessage = "El username es obligatorio")]
    public string Username { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    public string Password { get; set; } = null!;
}