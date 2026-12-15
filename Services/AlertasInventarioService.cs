using System.Net;
using TiendaLaLojanita.Models.DTO;
using TiendaLaLojanita.Models.Interfaces;
using TiendaLaLojanita.Utilidad;

namespace TiendaLaLojanita.Services
{
    public class AlertasInventarioService : IAlertasInventarioService
    {
        private readonly ApiClient _apiClient;
        private readonly object _sincronizacion = new();
        private Task<ResumenAlertasInventarioDTO>? _consultaEnCurso;

        public AlertasInventarioService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<ResumenAlertasInventarioDTO> ObtenerResumen()
        {
            Task<ResumenAlertasInventarioDTO> consulta;
            lock (_sincronizacion)
            {
                if (_consultaEnCurso == null || _consultaEnCurso.IsCompleted)
                    _consultaEnCurso = ConsultarResumen();
                consulta = _consultaEnCurso;
            }

            try
            {
                return await consulta;
            }
            finally
            {
                lock (_sincronizacion)
                {
                    if (ReferenceEquals(_consultaEnCurso, consulta))
                        _consultaEnCurso = null;
                }
            }
        }

        private async Task<ResumenAlertasInventarioDTO> ConsultarResumen()
        {
            try
            {
                var response = await _apiClient.GetAsync<ResumenAlertasInventarioDTO>("api/AlertasInventario/Resumen");
                var resumen = response.Value;

                if (resumen == null || resumen.StockBajo == null || resumen.ProximosACaducar == null ||
                    resumen.Caducados == null || resumen.StockBajo.Any(x => x == null) ||
                    resumen.ProximosACaducar.Any(x => x == null) || resumen.Caducados.Any(x => x == null))
                {
                    throw new ApiException(HttpStatusCode.OK, "El servidor devolvió un resumen de alertas inválido.");
                }

                return resumen;
            }
            catch (HttpRequestException)
            {
                throw new ApiException(null, "Se perdió la conexión al recibir las alertas de inventario.");
            }
            catch (IOException)
            {
                throw new ApiException(null, "No se pudo leer la respuesta de alertas de inventario.");
            }
            catch (TaskCanceledException)
            {
                throw new ApiException(null, "La solicitud de alertas de inventario excedió el tiempo de espera.");
            }
        }
    }
}
