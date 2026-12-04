using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Pages;

public sealed class IndexModel : PageModel
{
    private readonly PasajesApiClient _api;

    public IndexModel(PasajesApiClient api)
    {
        _api = api;
    }

    public List<PasajeDto> Pasajes { get; private set; } = new();

    public int Total { get; private set; }

    public int Pagina { get; private set; } = 1;

    public int Paginas { get; private set; } = 1;

    public async Task OnGetAsync(int pagina = 1)
    {
        var todosLosPasajes = await _api.ListarAsync();

        Total = todosLosPasajes.Count;
        Paginas = Math.Max(1, (int)Math.Ceiling(Total / 6.0));
        Pagina = Math.Clamp(pagina, 1, Paginas);

        Pasajes = todosLosPasajes
            .Skip((Pagina - 1) * 6)
            .Take(6)
            .ToList();
    }
}