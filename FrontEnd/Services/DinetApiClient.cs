using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Dinet.Client.WinForms.Models;
using Newtonsoft.Json;

namespace Dinet.Client.WinForms.Services
{
    /// <summary>Cliente HTTP hacia la API .NET 8. Si la API devuelve 400, el mensaje trae la regla de negocio violada.</summary>
    public class DinetApiClient
    {
        private readonly HttpClient _http;

        public DinetApiClient()
        {
            var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:7032/api/";
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        public async Task<ConsultaMovimientosResultadoDto> ConsultarMovimientosAsync(
            DateTime? fechaDesde, DateTime? fechaHasta, string tipoMovimiento, string nroDocumento,
            int pageNumber, int pageSize)
        {
            var query = ConstruirQueryString(new Dictionary<string, string>
            {
                ["fechaDesde"] = fechaDesde?.ToString("yyyy-MM-dd"),
                ["fechaHasta"] = fechaHasta?.ToString("yyyy-MM-dd"),
                ["tipoMovimiento"] = tipoMovimiento,
                ["nroDocumento"] = nroDocumento,
                ["pageNumber"] = pageNumber.ToString(),
                ["pageSize"] = pageSize.ToString()
            });

            return await GetAsync<ConsultaMovimientosResultadoDto>("movimientos" + query);
        }

        public Task RegistrarAsync(MovimientoDto movimiento) => PostAsync("movimientos", movimiento);

        public Task CorregirAsync(MovimientoDto movimiento) => PutAsync("movimientos", movimiento);

        public async Task EliminarAsync(MovimientoKeyDto key)
        {
            var query = ConstruirQueryString(new Dictionary<string, string>
            {
                ["CodCia"] = key.CodCia,
                ["CompaniaVenta3"] = key.CompaniaVenta3,
                ["AlmacenVenta"] = key.AlmacenVenta,
                ["TipoMovimiento"] = key.TipoMovimiento,
                ["TipoDocumento"] = key.TipoDocumento,
                ["NroDocumento"] = key.NroDocumento,
                ["CodItem"] = key.CodItem
            });

            var response = await _http.DeleteAsync("movimientos" + query);
            await LanzarSiHayError(response);
        }

        public async Task<List<StockDto>> ConsultarStockAsync(string codCia, string almacen, string codItem)
        {
            var query = ConstruirQueryString(new Dictionary<string, string>
            {
                ["codCia"] = codCia,
                ["almacen"] = almacen,
                ["codItem"] = codItem
            });

            return await GetAsync<List<StockDto>>("stock" + query);
        }

        public Task<List<CatalogoItemDto>> ListarTiposMovimientoAsync() => GetAsync<List<CatalogoItemDto>>("catalogos/tipos-movimiento");

        public Task<List<CatalogoItemDto>> ListarTiposDocumentoAsync() => GetAsync<List<CatalogoItemDto>>("catalogos/tipos-documento");

        private async Task<T> GetAsync<T>(string relativeUrl)
        {
            var response = await _http.GetAsync(relativeUrl);
            await LanzarSiHayError(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        private async Task PostAsync(string relativeUrl, object body)
        {
            var response = await _http.PostAsync(relativeUrl, ContenidoJson(body));
            await LanzarSiHayError(response);
        }

        private async Task PutAsync(string relativeUrl, object body)
        {
            var response = await _http.PutAsync(relativeUrl, ContenidoJson(body));
            await LanzarSiHayError(response);
        }

        private static HttpContent ContenidoJson(object body) =>
            new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

        private static async Task LanzarSiHayError(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            var contenido = await response.Content.ReadAsStringAsync();
            string mensaje;
            try
            {
                var error = JsonConvert.DeserializeAnonymousType(contenido, new { error = "" });
                mensaje = error?.error ?? contenido;
            }
            catch
            {
                mensaje = contenido;
            }

            throw new InvalidOperationException(string.IsNullOrWhiteSpace(mensaje)
                ? $"La API respondió {(int)response.StatusCode}."
                : mensaje);
        }

        private static string ConstruirQueryString(Dictionary<string, string> parametros)
        {
            var partes = parametros
                .Where(p => !string.IsNullOrEmpty(p.Value))
                .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}");

            var query = string.Join("&", partes);
            return string.IsNullOrEmpty(query) ? string.Empty : "?" + query;
        }
    }
}
