using System.Net.Http;
using System.Net.Http.Json;
using FrontEndStore.Models;


namespace FrontEndStore.Services;

public class IngenieroService
{
    private readonly HttpClient _http;

    public IngenieroService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<IngenieroDto>> GetIngenieroAsync()
    {
        return await _http.GetFromJsonAsync<List<IngenieroDto>>("api/Equipo/ingenieros")
            ?? new List<IngenieroDto>();
    }
}
