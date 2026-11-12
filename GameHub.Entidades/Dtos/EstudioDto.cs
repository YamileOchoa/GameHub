namespace GameHub.Entidades.Dtos;

/// <summary>DTO de lectura: lo que la API devuelve al cliente para un estudio.</summary>
public class EstudioDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Pais { get; set; } = string.Empty;

    public int AnioFundacion { get; set; }

    public string? SitioWeb { get; set; }

    /// <summary>Cantidad de videojuegos del estudio (en vez de exponer la colección completa).</summary>
    public int TotalVideojuegos { get; set; }
}
