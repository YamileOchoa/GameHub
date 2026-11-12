namespace GameHub.Negocio.Excepciones;

/// <summary>
/// Se lanza cuando un dato de entrada hace referencia a un recurso que no existe
/// (por ejemplo, crear un videojuego con un EstudioId inexistente).
/// El controlador la convierte en una respuesta 400 (ValidationProblem).
/// </summary>
public class RecursoNoEncontradoException : Exception
{
    public RecursoNoEncontradoException(string mensaje) : base(mensaje)
    {
    }
}
