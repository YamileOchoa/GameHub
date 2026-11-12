namespace GameHub.Negocio.Excepciones;

/// <summary>
/// Se lanza cuando una operación incumple una regla de negocio.
/// El controlador la convierte en una respuesta 409 Conflict.
/// </summary>
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje)
    {
    }
}
