namespace GameHub.Negocio.Configuracion;

public class JwtOpciones
{
    public string Clave { get; set; } = "";
    public string Emisor { get; set; } = "";
    public string Audiencia { get; set; } = "";
    public int Minutos { get; set; } = 60;
}