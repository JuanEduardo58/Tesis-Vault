using System.Windows;
using SGBTD.Client.Services;
using SGBTD.Client.ViewModels;

namespace SGBTD.Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Instanciamos el cliente que habla con la API
            var api = new ApiClient();

            // 2. Instanciamos el ViewModel y le pasamos el cliente
            var viewModel = new TesisViewModel(api);

            // 3. CONEXIÓN CLAVE: El DataContext le dice al XAML de dónde sacar los datos
            this.DataContext = viewModel;
        }
    }
}