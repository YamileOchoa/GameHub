using GameHub.Tiendas.Modelos;

namespace GameHub.Tiendas.Datos;

/// <summary>Datos en memoria: este microservicio no usa base de datos.</summary>
public class TiendaRepositorio
{
    private readonly List<Tienda> _tiendas =
    [
        new(1, "Pixel Store", "Lima", "Av. Larco 345, Miraflores", "10:00 - 21:00", ["PC", "PlayStation 5", "Nintendo Switch"]),
        new(2, "Zona Gamer", "Arequipa", "Calle Mercaderes 212", "09:00 - 20:00", ["PlayStation 5", "Xbox Series X"]),
        new(3, "Level Up", "Trujillo", "Jr. Pizarro 480", "10:00 - 20:00", ["PC", "Nintendo Switch"]),
        new(4, "Insert Coin", "Cusco", "Av. El Sol 615", "11:00 - 21:00", ["Xbox Series X", "Nintendo Switch"])
    ];

    public IReadOnlyList<Tienda> ObtenerTodas() => _tiendas;

    public Tienda? ObtenerPorId(int id) => _tiendas.FirstOrDefault(t => t.Id == id);
}
