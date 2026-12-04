using System.ComponentModel.DataAnnotations;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Pages;

public sealed class EditModel(PasajesApiClient api) : PageModel
{
    [BindProperty] public EditInput Input { get; set; } = new();
    public SelectList Pasajeros { get; private set; } = new(Array.Empty<PasajeroDto>(), "IdPasajero", "NombrePasajero");
    public sealed class EditInput
    {
        public int IdPasaje { get; set; }
        [Required] public int IdPasajero { get; set; }
        [Required] public int IdVuelo { get; set; }
        [Required] public DateTime FechaCompra { get; set; }
        [Range(0.01, 99999999)] public decimal PrecioPagado { get; set; }
        [Required, StringLength(30)] public string Estado { get; set; } = "";
    }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await api.ObtenerAsync(id); if (p is null) return NotFound();
        Input = new() { IdPasaje = p.IdPasaje, IdPasajero = p.IdPasajero, IdVuelo = p.IdVuelo, FechaCompra = p.FechaCompra, PrecioPagado = p.PrecioPagado, Estado = p.Estado };
        await CargarPasajeros(); return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { await CargarPasajeros(); return Page(); }
        using var response = await api.ActualizarAsync(Input.IdPasaje, new ActualizarPasajeDto { IdPasajero = Input.IdPasajero, IdVuelo = Input.IdVuelo, FechaCompra = Input.FechaCompra, PrecioPagado = Input.PrecioPagado, Estado = Input.Estado });
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return NotFound();
        if (!response.IsSuccessStatusCode) { ModelState.AddModelError(string.Empty, "La API no pudo actualizar el pasaje."); await CargarPasajeros(); return Page(); }
        TempData["Mensaje"] = $"Pasaje {Input.IdPasaje} actualizado correctamente.";
        return RedirectToPage("/Index");
    }
    private async Task CargarPasajeros() => Pasajeros = new SelectList(await api.PasajerosAsync(), "IdPasajero", "NombrePasajero", Input.IdPasajero);
}
