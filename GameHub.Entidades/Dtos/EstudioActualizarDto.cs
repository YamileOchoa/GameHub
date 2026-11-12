using System.ComponentModel.DataAnnotations;

namespace GameHub.Entidades.Dtos;

/// <summary>DTO de entrada para actualizar un estudio existente (PUT). El Id viaja en la ruta, no en el cuerpo.</summary>
public class EstudioActualizarDto
{
    [Required(ErrorMessage = "El nombre del estudio es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El país debe tener entre 2 y 60 caracteres.")]
    public string Pais { get; set; } = string.Empty;

    [Range(1800, 2100, ErrorMessage = "El año de fundación debe estar entre 1800 y 2100.")]
    public int AnioFundacion { get; set; }

    [StringLength(200, ErrorMessage = "El sitio web no puede superar los 200 caracteres.")]
    [Url(ErrorMessage = "El sitio web debe ser una URL válida (por ejemplo, https://ejemplo.com).")]
    public string? SitioWeb { get; set; }
}
