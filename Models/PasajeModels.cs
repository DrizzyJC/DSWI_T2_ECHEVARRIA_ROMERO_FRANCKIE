namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;

public sealed class PasajeDto
{
    public int IdPasaje { get; set; }
    public DateTime FechaCompra { get; set; }
    public decimal PrecioPagado { get; set; }
    public string Estado { get; set; } = "";
    public int IdPasajero { get; set; }
    public string NombrePasajero { get; set; } = "";
    public int IdVuelo { get; set; }
    public string Ruta { get; set; } = "";
    public string Aerolinea { get; set; } = "";
    public DateTime FechaSalida { get; set; }
}
public sealed class PasajeroDto { public int IdPasajero { get; set; } public string NombrePasajero { get; set; } = ""; }
public sealed class ActualizarPasajeDto
{
    public int IdPasajero { get; set; }
    public int IdVuelo { get; set; }
    public DateTime FechaCompra { get; set; }
    public decimal PrecioPagado { get; set; }
    public string Estado { get; set; } = "";
}
