namespace Componentes.Tareas
{
    /// <summary>
    /// Estado de una tarea separado del control visual (apartado 3.9.3).
    /// Es la clase que se serializa a JSON, nunca el control entero.
    /// </summary>
    /// <param name="Titulo">Título de la tarea.</param>
    /// <param name="Descripcion">Descripción de la tarea.</param>
    /// <param name="Estado">Columna en la que está la tarea.</param>
    public record TareaDatos(string Titulo, string Descripcion, EstadoTarea Estado);
}
