using System.Data;
using DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_ECHEVARRIA_ROMERO_FRANCKIE.Data;

public sealed class PasajesRepository(IConfiguration configuration)
{
    private readonly string _cs = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Configure DefaultConnection.");

    public async Task<List<PasajeDto>> ListarAsync()
    {
        var list = new List<PasajeDto>();
        await using var cn = new SqlConnection(_cs);
        await using var cmd = new SqlCommand("dbo.usp_ListarPasajes", cn) { CommandType = CommandType.StoredProcedure };
        await cn.OpenAsync(); await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync()) list.Add(Map(rd));
        return list;
    }
    public async Task<List<PasajeroDto>> PasajerosAsync()
    {
        var list = new List<PasajeroDto>();
        await using var cn = new SqlConnection(_cs);
        await using var cmd = new SqlCommand("dbo.usp_ListarPasajeros", cn) { CommandType = CommandType.StoredProcedure };
        await cn.OpenAsync(); await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync()) list.Add(new PasajeroDto { IdPasajero = rd.GetInt32(rd.GetOrdinal("IdPasajero")), NombrePasajero = rd.GetString(rd.GetOrdinal("NombrePasajero")) });
        return list;
    }
    public async Task<PasajeDto?> ObtenerAsync(int id)
    {
        await using var cn = new SqlConnection(_cs);
        await using var cmd = new SqlCommand("dbo.usp_ObtenerPasaje", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@id_pasaje", SqlDbType.Int).Value = id;
        await cn.OpenAsync(); await using var rd = await cmd.ExecuteReaderAsync();
        return await rd.ReadAsync() ? Map(rd) : null;
    }
    public async Task<bool> ActualizarAsync(int id, ActualizarPasajeDto item)
    {
        await using var cn = new SqlConnection(_cs);
        await using var cmd = new SqlCommand("dbo.usp_ActualizarPasaje", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@id_pasaje", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@id_pasajero", SqlDbType.Int).Value = item.IdPasajero;
        cmd.Parameters.Add("@id_vuelo", SqlDbType.Int).Value = item.IdVuelo;
        cmd.Parameters.Add("@fecha_compra", SqlDbType.DateTime2).Value = item.FechaCompra;
        var price = cmd.Parameters.Add("@precio_pagado", SqlDbType.Decimal); price.Precision = 10; price.Scale = 2; price.Value = item.PrecioPagado;
        cmd.Parameters.Add("@estado", SqlDbType.NVarChar, 30).Value = item.Estado;
        await cn.OpenAsync(); return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
    }
    private static PasajeDto Map(SqlDataReader r) => new()
    {
        IdPasaje = r.GetInt32(r.GetOrdinal("IdPasaje")), FechaCompra = r.GetDateTime(r.GetOrdinal("FechaCompra")),
        PrecioPagado = r.GetDecimal(r.GetOrdinal("PrecioPagado")), Estado = r.GetString(r.GetOrdinal("Estado")),
        IdPasajero = r.GetInt32(r.GetOrdinal("IdPasajero")), NombrePasajero = r.GetString(r.GetOrdinal("NombrePasajero")),
        IdVuelo = r.GetInt32(r.GetOrdinal("IdVuelo")), Ruta = r.GetString(r.GetOrdinal("Ruta")),
        Aerolinea = r.GetString(r.GetOrdinal("Aerolinea")), FechaSalida = r.GetDateTime(r.GetOrdinal("FechaSalida"))
    };
}
