using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaLaLojanita.Models.DTO
{
    public class ResumenVentasDiarioDTO
    {
        public ArticuloMinDTO Articulo { get; set; }
        public TransaccionInventarioDTO TransaccionesDTO { get; set; }
        public decimal CantidadVendida { get; set; }
        public decimal ValorVenta { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorImpuestos { get; set; }
        public decimal UtilidadBruta { get; set; }
        public List<DetalleImpuestoDTO> Impuestos { get; set; } = [];
    }
}