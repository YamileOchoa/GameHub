using System.ComponentModel.DataAnnotations;

namespace GameHub.Entidades.Dtos;

/// <summary>DTO de entrada para registrar un videojuego (POST).</summary>
public class VideojuegoCrearDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150, MinimumLength = 1, ErrorMessage = "El título debe tener entre 1 y 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El género es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El género debe tener entre 2 y 50 caracteres.")]
    public string Genero { get; set; } = string.Empty;

    [Required(ErrorMessage = "La plataforma es obligatoria.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La plataforma debe tener entre 2 y 50 caracteres.")]
    public string Plataforma { get; set; } = string.Empty;

    // Nullable a propósito: así [Required] puede detectar que el cliente no envió la fecha.
    [Required(ErrorMessage = "La fecha de lanzamiento es obligatoria.")]
    public DateOnly? FechaLanzamiento { get; set; }

    [Range(0.0, 9999.99, ErrorMessage = "El precio debe estar entre 0 y 9999.99.")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "La clasificación es obligatoria.")]
    [RegularExpression(@"^(E|E10\+|T|M|AO)$", ErrorMessage = "La clasificación debe ser E, E10+, T, M o AO.")]
    public string Clasificacion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un EstudioId válido.")]
    public int EstudioId { get; set; }
}
