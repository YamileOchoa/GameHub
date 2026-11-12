namespace GameHub.Entidades;

/// <summary>
/// Videojuego publicado por un estudio (lado "N" de la relación 1:N).
/// </summary>
public partial class Videojuego
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Genero { get; set; } = null!;

    public string Plataforma { get; set; } = null!;

    public DateOnly FechaLanzamiento { get; set; }

    public decimal Precio { get; set; }

    public string Clasificacion { get; set; } = null!;

    // Clave foránea hacia Estudio.
    public int EstudioId { get; set; }

    // Propiedad de navegación: el estudio que desarrolló el juego.
    public virtual Estudio Estudio { get; set; } = null!;
}
