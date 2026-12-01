using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Componentes.Tareas
{
    /// <summary>
    /// Tablero reutilizable con tres columnas (Pendiente, En proceso y Hecho)
    /// que contiene tarjetas <see cref="TarjetaTarea"/>.
    /// </summary>
    public partial class TableroTareas : UserControl
    {
        public TableroTareas()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Se produce cada vez que se añade, mueve o elimina una tarea.
        /// La aplicación lo usa, por ejemplo, para guardar las tareas.
        /// </summary>
        [Category("Tablero")]
        [Description("Se produce al añadir, mover o eliminar una tarea.")]
        public event EventHandler? TareasCambiadas;

        /// <summary>Lanza el evento <see cref="TareasCambiadas"/>.</summary>
        protected virtual void OnTareasCambiadas() => TareasCambiadas?.Invoke(this, EventArgs.Empty);

        // ───────────────────────── Métodos públicos ─────────────────────────

        /// <summary>
        /// Añade una tarea nueva a la columna «Pendiente».
        /// </summary>
        /// <param name="titulo">Título de la tarea.</param>
        /// <param name="descripcion">Descripción de la tarea.</param>
        /// <returns>La tarjeta creada.</returns>
        public TarjetaTarea AgregarTarea(string titulo, string descripcion)
        {
            TarjetaTarea tarjeta = CrearTarjeta(titulo, descripcion, EstadoTarea.Pendiente);
            OnTareasCambiadas();
            return tarjeta;
        }

        /// <summary>
        /// Devuelve el estado de todas las tareas del tablero, columna a columna.
        /// </summary>
        public List<TareaDatos> ObtenerTareas()
        {
            var tareas = new List<TareaDatos>();
            foreach (StackPanel panel in new[] { panelPendiente, panelEnProceso, panelHecho })
                foreach (TarjetaTarea t in panel.Children.OfType<TarjetaTarea>())
                    tareas.Add(new TareaDatos(t.Titulo, t.Descripcion, t.Estado));
            return tareas;
        }

        /// <summary>
        /// Vacía el tablero y coloca cada tarea en la columna de su estado.
        /// </summary>
        /// <param name="tareas">Tareas que se cargan, por ejemplo desde un archivo JSON.</param>
        public void CargarTareas(IEnumerable<TareaDatos> tareas)
        {
            panelPendiente.Children.Clear();
            panelEnProceso.Children.Clear();
            panelHecho.Children.Clear();

            foreach (TareaDatos tarea in tareas)
                CrearTarjeta(tarea.Titulo, tarea.Descripcion, tarea.Estado);
        }

        // ───────────────────────── Lógica interna ─────────────────────────

        // Crea la tarjeta, se suscribe a sus eventos y la coloca en su columna
        private TarjetaTarea CrearTarjeta(string titulo, string descripcion, EstadoTarea estado)
        {
            var tarjeta = new TarjetaTarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Estado = estado
            };

            tarjeta.AvanzarSolicitado += Tarjeta_AvanzarSolicitado;
            tarjeta.EliminarSolicitado += Tarjeta_EliminarSolicitado;

            PanelDe(estado).Children.Add(tarjeta);
            return tarjeta;
        }

        // → mueve la tarjeta a la columna siguiente y actualiza su Estado
        private void Tarjeta_AvanzarSolicitado(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            var tarjeta = (TarjetaTarea)sender;
            if (tarjeta.Estado == EstadoTarea.Hecho) return;   // ya está en la última columna

            MoverTarjeta(tarjeta, tarjeta.Estado + 1);
        }

        // Eliminar quita la tarjeta del tablero
        private void Tarjeta_EliminarSolicitado(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            var tarjeta = (TarjetaTarea)sender;

            tarjeta.AvanzarSolicitado -= Tarjeta_AvanzarSolicitado;
            tarjeta.EliminarSolicitado -= Tarjeta_EliminarSolicitado;
            PanelDe(tarjeta.Estado).Children.Remove(tarjeta);

            OnTareasCambiadas();
        }

        private void MoverTarjeta(TarjetaTarea tarjeta, EstadoTarea nuevoEstado)
        {
            PanelDe(tarjeta.Estado).Children.Remove(tarjeta);
            tarjeta.Estado = nuevoEstado;
            PanelDe(nuevoEstado).Children.Add(tarjeta);

            OnTareasCambiadas();
        }

        private StackPanel PanelDe(EstadoTarea estado) => estado switch
        {
            EstadoTarea.Pendiente => panelPendiente,
            EstadoTarea.EnProceso => panelEnProceso,
            _ => panelHecho
        };

        // ───────────────────────── Arrastrar y soltar (Fase 5) ─────────────────────────

        private void Columna_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(TarjetaTarea))
                ? DragDropEffects.Move
                : DragDropEffects.None;
            e.Handled = true;
        }

        private void Columna_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(TarjetaTarea)) is not TarjetaTarea tarjeta) return;

            var destino = (EstadoTarea)((FrameworkElement)sender).Tag;
            if (tarjeta.Estado != destino)
                MoverTarjeta(tarjeta, destino);

            e.Handled = true;
        }
    }
}
