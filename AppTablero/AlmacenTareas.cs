using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Componentes.Tareas;

namespace AppTablero
{
    /// <summary>
    /// Guarda y carga las tareas del tablero en un archivo JSON (apartado 3.9.3).
    /// Solo se serializa el estado (<see cref="TareaDatos"/>), nunca los controles.
    /// </summary>
    public static class AlmacenTareas
    {
        /// <summary>Ruta del archivo: junto al ejecutable de la aplicación.</summary>
        public static readonly string Ruta = Path.Combine(AppContext.BaseDirectory, "tareas.json");

        private static readonly JsonSerializerOptions Opciones = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // guarda "ñ" y tildes tal cual
            Converters = { new JsonStringEnumConverter() }   // guarda "EnProceso" en vez de 1
        };

        public static void Guardar(List<TareaDatos> tareas) =>
            File.WriteAllText(Ruta, JsonSerializer.Serialize(tareas, Opciones));

        public static List<TareaDatos> Cargar() =>
            File.Exists(Ruta)
                ? JsonSerializer.Deserialize<List<TareaDatos>>(File.ReadAllText(Ruta), Opciones) ?? new()
                : new();
    }
}
