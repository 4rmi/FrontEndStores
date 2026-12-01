using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using FrontEndStore.Models;

namespace FrontEndStore.Services
{
    public class EquipoService
    {
        private readonly HttpClient _httpClient;

        public EquipoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obtener todos los equipos
        public async Task <List<EquipoDto>> GetEquipoAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<EquipoDto>>("api/Equipo/");
        }

        // Obtener un equipo por ID
        public async Task<EquipoDto> GetEquipoByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<EquipoDto>($"api/Equipo/{id}");
        }

        // Crear nuevo equipo
        public async Task<EquipoDto> CreateEquipoAsync(EquipoInsertDto equipo)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Equipo/", equipo);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EquipoDto>();
        }

        // Actualizar equipo
        public async Task<EquipoDto> UpdateEquipoAsync(int id, EquipoUpdateDto equipo)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Equipo/{id}", equipo);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<EquipoDto>();
        }

        // Eliminar equipo
        public async Task DeleteEquipoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Equipo/{id}");
            response.EnsureSuccessStatusCode();
        }

    }
}
