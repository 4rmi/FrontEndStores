using System.Net.Http;
using System.Net.Http.Json;
using FrontEndStore.Models;
namespace FrontEndStore.Services;

public class TipoEquipoService
{
    private readonly HttpClient _http;

    public TipoEquipoService(HttpClient http)
    {
        _http = http;
    }

    public async  Task<List<TipoEquipoDTO>> GetTipoEquipoAsync()
    {
        return await _http.GetFromJsonAsync<List<TipoEquipoDTO>>("api/Equipo/tipos-equipo")
            ?? new List<TipoEquipoDTO>();
    }


}
