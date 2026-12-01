using System.Net.Http;
using System.Net.Http.Json;
using FrontEndStore.Models;

namespace FrontEndStore.Services;


public class MarcaService
{
    private readonly HttpClient _http;

    public MarcaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<MarcaDto>> GetMarcaAsync()
    {
        return await _http.GetFromJsonAsync<List<MarcaDto>>("api/Equipo/marcas")
            ?? new List<MarcaDto>();
    }

}
