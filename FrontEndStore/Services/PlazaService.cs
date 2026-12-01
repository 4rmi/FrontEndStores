using System.Net.Http;
using System.Net.Http.Json;
using FrontEndStore.Models;


namespace FrontEndStore.Services;

public class PlazaService
{
    private readonly HttpClient _http;

    public PlazaService(HttpClient http)
    {
        _http = http; 
    }

    public  async Task<List<PlazaDto>> GetPlazaAsync()
    {
        return await _http.GetFromJsonAsync<List<PlazaDto>>("api/Equipo/plazas")
            ?? new List<PlazaDto>();
    }
}
