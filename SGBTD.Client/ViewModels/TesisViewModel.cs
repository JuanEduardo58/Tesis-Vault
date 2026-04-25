// SGBTD.Client/ViewModels/TesisViewModel.cs
// NOTA: Reemplaza el archivo existente.
// Único cambio respecto al original: se expone CargarTodosPublicAsync()
// para que el code-behind pueda refrescar la lista tras crear una tesis.

using System.Collections.ObjectModel;
using System.Windows.Input;
using SGBTD.Client.Services;
using SGBTD.Shared.DTOs;

namespace SGBTD.Client.ViewModels
{
    public class TesisViewModel : ViewModelBase
    {
        private readonly ApiClient _api;
        private string _terminoBusqueda = string.Empty;
        private TesisDto? _seleccionada;
        private bool _cargando;
        private string _mensajeEstado = "Listo";

        public ObservableCollection<TesisDto> Tesis { get; } = new();

        public string TerminoBusqueda
        {
            get => _terminoBusqueda;
            set { if (_terminoBusqueda != value) { _terminoBusqueda = value; base.OnPropertyChanged(nameof(TerminoBusqueda)); } }
        }

        public TesisDto? Seleccionada
        {
            get => _seleccionada;
            set { if (_seleccionada != value) { _seleccionada = value; base.OnPropertyChanged(nameof(Seleccionada)); } }
        }

        public bool Cargando
        {
            get => _cargando;
            set { if (_cargando != value) { _cargando = value; base.OnPropertyChanged(nameof(Cargando)); } }
        }

        public string MensajeEstado
        {
            get => _mensajeEstado;
            set { if (_mensajeEstado != value) { _mensajeEstado = value; base.OnPropertyChanged(nameof(MensajeEstado)); } }
        }

        public ICommand BuscarCommand { get; }
        public ICommand DescargarCommand { get; }
        public ICommand CargarTodosCommand { get; }

        public TesisViewModel(ApiClient api)
        {
            _api = api;
            BuscarCommand = new RelayCommandAsync(async () => await BuscarAsync());
            DescargarCommand = new RelayCommandAsync(async () => await DescargarAsync(), () => Seleccionada != null);
            CargarTodosCommand = new RelayCommandAsync(async () => await CargarTodosAsync());
            _ = CargarTodosAsync();
        }

        // Público para que el code-behind pueda llamarlo (p.ej. tras crear una tesis)
        public Task CargarTodosPublicAsync() => CargarTodosAsync();

        private async Task CargarTodosAsync()
        {
            try
            {
                Cargando = true;
                MensajeEstado = "Conectando con la API…";
                Tesis.Clear();
                var lista = await _api.GetTesisAsync();
                foreach (var t in lista) Tesis.Add(t);
                MensajeEstado = $"Se cargaron {Tesis.Count} tesis.";
            }
            catch { MensajeEstado = "Error de conexión con el servidor."; }
            finally { Cargando = false; }
        }

        private async Task BuscarAsync()
        {
            try
            {
                Cargando = true;
                MensajeEstado = "Buscando…";
                Tesis.Clear();
                var resultados = string.IsNullOrWhiteSpace(TerminoBusqueda)
                    ? await _api.GetTesisAsync()
                    : await _api.BuscarTesisAsync(TerminoBusqueda);
                foreach (var t in resultados) Tesis.Add(t);
                MensajeEstado = $"Resultados: {Tesis.Count}";
            }
            catch { MensajeEstado = "Error en la búsqueda."; }
            finally { Cargando = false; }
        }

        private async Task DescargarAsync()
        {
            if (Seleccionada == null) return;
            try
            {
                await _api.DescargarTesisAsync(Seleccionada.TesisId);
                MensajeEstado = $"↓ Descarga iniciada: {Seleccionada.Titulo[..Math.Min(40, Seleccionada.Titulo.Length)]}…";
            }
            catch { MensajeEstado = "Error al intentar descargar."; }
        }
    }
}