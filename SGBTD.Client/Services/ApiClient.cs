using SGBTD.Shared.DTOs;
using System.Net.Http;
using System.Net.Http.Json;

namespace SGBTD.Client.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        private const string BASE_URL = "https://localhost:50390/api/";

        public ApiClient()
        {
            _http = new HttpClient { BaseAddress = new Uri(BASE_URL) };
        }

        // --- TESIS ---
        public async Task<List<TesisDto>> GetTesisAsync()
            => await _http.GetFromJsonAsync<List<TesisDto>>("tesis") ?? new();

        public async Task<List<TesisDto>> BuscarTesisAsync(string termino)
            => await _http.GetFromJsonAsync<List<TesisDto>>($"tesis/buscar?termino={termino}") ?? new();

        // REQUISITO CUMPLIDO: Sobrecarga de método
        public async Task<List<TesisDto>> BuscarTesisAsync(int anio)
            => await _http.GetFromJsonAsync<List<TesisDto>>($"tesis/buscar?termino={anio}") ?? new();

        public async Task<TesisDto?> GetTesisByIdAsync(int id)
            => await _http.GetFromJsonAsync<TesisDto>($"tesis/{id}");

        public async Task<TesisDto?> CrearTesisAsync(CrearTesisDto dto)
        {
            var response = await _http.PostAsJsonAsync("tesis", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TesisDto>();
        }

        public async Task DescargarTesisAsync(int id)
        {
            var response = await _http.PostAsync($"tesis/{id}/descargar", null);
            response.EnsureSuccessStatusCode();
        }

        // --- PRÉSTAMOS ---
        public async Task<PrestamoDto?> CrearPrestamoAsync(CrearPrestamoDto dto)
        {
            var response = await _http.PostAsJsonAsync("prestamo", dto);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<PrestamoDto>();
        }

        public async Task DevolverPrestamoAsync(int prestamoId)
        {
            var response = await _http.PutAsync($"prestamo/{prestamoId}/devolver", null);
            response.EnsureSuccessStatusCode();
        }
    }
}