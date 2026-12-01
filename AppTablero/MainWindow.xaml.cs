using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace AppTablero
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Al abrir la ventana se cargan las tareas guardadas en el JSON
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                tablero.CargarTareas(AlmacenTareas.Cargar());
            }
            catch (Exception ex) when (ex is IOException or JsonException)
            {
                MessageBox.Show($"No se han podido cargar las tareas guardadas.\n{ex.Message}",
                    "Tablero de tareas", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            txtTitulo.Focus();
        }

        private void BtnAnadir_Click(object sender, RoutedEventArgs e) => AnadirTarea();

        // Enter en cualquiera de los dos campos también añade la tarea
        private void Campo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) AnadirTarea();
        }

        private void AnadirTarea()
        {
            string titulo = txtTitulo.Text.Trim();
            if (string.IsNullOrEmpty(titulo))
            {
                MessageBox.Show("Escribe un título para la tarea.", "Tablero de tareas",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                txtTitulo.Focus();
                return;
            }

            tablero.AgregarTarea(titulo, txtDescripcion.Text.Trim());

            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtTitulo.Focus();
        }

        // Cada vez que cambia el tablero se guarda en el JSON
        private void Tablero_TareasCambiadas(object? sender, EventArgs e)
        {
            try
            {
                AlmacenTareas.Guardar(tablero.ObtenerTareas());
            }
            catch (IOException ex)
            {
                MessageBox.Show($"No se han podido guardar las tareas.\n{ex.Message}",
                    "Tablero de tareas", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
