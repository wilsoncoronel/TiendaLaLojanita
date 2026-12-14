using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaLaLojanita.Models.DTO
{
    public class DetalleAjusteInventarioCrearDTO
    {
        public int IdAjusteInventario { get; set; }

        public int IdLote { get; set; }

        public decimal Cantidad { get; set; }

        public decimal CostoUnitario { get; set; }

        public bool Estado { get; set; }
    }
}
