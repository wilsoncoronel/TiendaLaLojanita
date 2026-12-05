using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TiendaLaLojanita.Models.DTO;

namespace TiendaLaLojanita.Models.Interfaces
{
    public interface IImpuestoService
    {
        Task<int> CrearImpuesto(ImpuestoCrearDTO impuestoCreacionDto);
        Task<bool> EditarImpuesto(ImpuestoEditarDTO impuestoEditarDto);
        Task<List<ImpuestoDTO>> ListarImpuestos();
        Task<List<EstadoImpuestoDTO>> ListarEstadosImpuestos();
        Task<List<TipoImpuestoDTO>> ListarTipoImpuestos();
    }
}
