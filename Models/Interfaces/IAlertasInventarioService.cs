using TiendaLaLojanita.Models.DTO;

namespace TiendaLaLojanita.Models.Interfaces
{
    public interface IAlertasInventarioService
    {
        Task<ResumenAlertasInventarioDTO> ObtenerResumen();
    }
}
