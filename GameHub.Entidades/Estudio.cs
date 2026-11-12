namespace GameHub.Entidades;

/// <summary>
/// Estudio desarrollador de videojuegos (lado "1" de la relación 1:N).
/// Entidad generada con Scaffold (base de datos primero) y movida a este proyecto.
/// Nunca se devuelve desde la API: para eso existen los DTOs.
/// </summary>
public partial class Estudio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public int AnioFundacion { get; set; }

    public string? SitioWeb { get; set; }

    // Propiedad de navegación: un estudio tiene muchos videojuegos.
    public virtual ICollection<Videojuego> Videojuegos { get; set; } = new List<Videojuego>();
}
