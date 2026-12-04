using System.Net.Http.Json;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;

namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Services;

public sealed class PasajesApiClient(HttpClient http)
{
    public async Task<List<PasajeDto>> ListarAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<PasajeDto>>("api/Pasajes", ct) ?? [];

    public async Task<PasajeDto?> ObtenerAsync(int id, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<PasajeDto>($"api/Pasajes/{id}", ct);

    public async Task<List<PasajeroDto>> PasajerosAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<PasajeroDto>>("api/Pasajes/pasajeros", ct) ?? [];

    public async Task<HttpResponseMessage> ActualizarAsync(int id, ActualizarPasajeDto item, CancellationToken ct = default) =>
        await http.PutAsJsonAsync($"api/Pasajes/{id}", item, ct);
}
