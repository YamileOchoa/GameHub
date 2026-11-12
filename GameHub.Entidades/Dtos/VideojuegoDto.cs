namespace GameHub.Entidades.Dtos;

/// <summary>DTO de lectura: lo que la API devuelve al cliente para un videojuego.</summary>
public class VideojuegoDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Genero { get; set; } = string.Empty;

    public string Plataforma { get; set; } = string.Empty;

    public DateOnly FechaLanzamiento { get; set; }

    public decimal Precio { get; set; }

    public string Clasificacion { get; set; } = string.Empty;

    public int EstudioId { get; set; }

    /// <summary>Nombre del estudio (en lugar del objeto Estudio completo).</summary>
    public string Estudio { get; set; } = string.Empty;
}
