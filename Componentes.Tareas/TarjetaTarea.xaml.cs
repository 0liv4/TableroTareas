using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Componentes.Tareas
{
    /// <summary>
    /// Tarjeta reutilizable que muestra una tarea con su título, su descripción
    /// y los botones para avanzarla de columna o eliminarla.
    /// </summary>
    [DefaultEvent(nameof(AvanzarSolicitado))]
    public partial class TarjetaTarea : UserControl
    {
        public TarjetaTarea()
        {
            InitializeComponent();
        }

        // ───────────────────────── Propiedades (DependencyProperty) ─────────────────────────

        /// <summary>Identifica la propiedad de dependencia <see cref="Titulo"/>.</summary>
        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(nameof(Titulo), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata("Sin título"));

        /// <summary>Título de la tarea.</summary>
        [Category("Tarea")]
        [Description("Título de la tarea que muestra la tarjeta.")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        /// <summary>Identifica la propiedad de dependencia <see cref="Descripcion"/>.</summary>
        public static readonly DependencyProperty DescripcionProperty =
            DependencyProperty.Register(nameof(Descripcion), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata(string.Empty));

        /// <summary>Descripción de la tarea.</summary>
        [Category("Tarea")]
        [Description("Texto descriptivo de la tarea.")]
        public string Descripcion
        {
            get => (string)GetValue(DescripcionProperty);
            set => SetValue(DescripcionProperty, value);
        }

        /// <summary>Identifica la propiedad de dependencia <see cref="Estado"/>.</summary>
        public static readonly DependencyProperty EstadoProperty =
            DependencyProperty.Register(nameof(Estado), typeof(EstadoTarea), typeof(TarjetaTarea),
                new PropertyMetadata(EstadoTarea.Pendiente, OnEstadoCambiado));

        /// <summary>Columna en la que está la tarea. Por defecto, Pendiente.</summary>
        [Category("Tarea")]
        [Description("Estado de la tarea: Pendiente, EnProceso o Hecho. Empieza en Pendiente.")]
        public EstadoTarea Estado
        {
            get => (EstadoTarea)GetValue(EstadoProperty);
            set => SetValue(EstadoProperty, value);
        }

        // Una tarea en «Hecho» ya no puede avanzar: se desactiva el botón →
        private static void OnEstadoCambiado(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tarjeta = (TarjetaTarea)d;
            tarjeta.btnAvanzar.IsEnabled = (EstadoTarea)e.NewValue != EstadoTarea.Hecho;
        }

        // ───────────────────────── Eventos enrutados (RoutedEvent) ─────────────────────────

        /// <summary>Identifica el evento enrutado <see cref="AvanzarSolicitado"/>.</summary>
        public static readonly RoutedEvent AvanzarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(nameof(AvanzarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        /// <summary>Se produce al pulsar el botón → de la tarjeta.</summary>
        [Category("Tarea")]
        [Description("Se produce al pulsar el botón → para mover la tarea a la columna siguiente.")]
        public event RoutedEventHandler AvanzarSolicitado
        {
            add => AddHandler(AvanzarSolicitadoEvent, value);
            remove => RemoveHandler(AvanzarSolicitadoEvent, value);
        }

        /// <summary>Lanza el evento <see cref="AvanzarSolicitado"/>.</summary>
        protected virtual void OnAvanzarSolicitado()
            => RaiseEvent(new RoutedEventArgs(AvanzarSolicitadoEvent, this));

        /// <summary>Identifica el evento enrutado <see cref="EliminarSolicitado"/>.</summary>
        public static readonly RoutedEvent EliminarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(nameof(EliminarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        /// <summary>Se produce al pulsar el botón Eliminar de la tarjeta.</summary>
        [Category("Tarea")]
        [Description("Se produce al pulsar el botón Eliminar.")]
        public event RoutedEventHandler EliminarSolicitado
        {
            add => AddHandler(EliminarSolicitadoEvent, value);
            remove => RemoveHandler(EliminarSolicitadoEvent, value);
        }

        /// <summary>Lanza el evento <see cref="EliminarSolicitado"/>.</summary>
        protected virtual void OnEliminarSolicitado()
            => RaiseEvent(new RoutedEventArgs(EliminarSolicitadoEvent, this));

        // Los clics de los botones internos se reenvían como eventos propios (3.8.4)
        private void BtnAvanzar_Click(object sender, RoutedEventArgs e) => OnAvanzarSolicitado();

        private void BtnEliminar_Click(object sender, RoutedEventArgs e) => OnEliminarSolicitado();

        // ───────────────────────── Arrastrar y soltar (Fase 5) ─────────────────────────

        private Point? inicioArrastre;

        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonDown(e);
            // Si se pulsa uno de los botones no se empieza a arrastrar
            inicioArrastre = EstaDentroDeUnBoton(e.OriginalSource as DependencyObject)
                ? null
                : e.GetPosition(this);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (inicioArrastre is not Point inicio || e.LeftButton != MouseButtonState.Pressed)
                return;

            Vector desplazamiento = e.GetPosition(this) - inicio;
            if (Math.Abs(desplazamiento.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(desplazamiento.Y) < SystemParameters.MinimumVerticalDragDistance)
                return;

            inicioArrastre = null;
            // El tablero recibe la tarjeta en su evento Drop
            DragDrop.DoDragDrop(this, new DataObject(typeof(TarjetaTarea), this), DragDropEffects.Move);
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            inicioArrastre = null;
        }

        private bool EstaDentroDeUnBoton(DependencyObject? elemento)
        {
            while (elemento != null && elemento != this)
            {
                if (elemento is Button) return true;
                elemento = elemento is Visual
                    ? VisualTreeHelper.GetParent(elemento)
                    : LogicalTreeHelper.GetParent(elemento);
            }
            return false;
        }
    }
}
