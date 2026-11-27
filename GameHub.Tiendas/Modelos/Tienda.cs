namespace GameHub.Tiendas.Modelos;

public record Tienda(
    int Id,
    string Nombre,
    string Ciudad,
    string Direccion,
    string Horario,
    string[] Plataformas);
