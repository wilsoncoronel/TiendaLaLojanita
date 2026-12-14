using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaLaLojanita.Models.DTO
{
    public class DetalleCompraDTO
    {
        public int Id { get; set; }
        public int IdCompra { get; set; }
        public int IdArticulo { get; set; }
        public string? Lote { get; set; }
        public string? Codigo { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal Cantidad { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVenta { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ImpuestoValor { get; set; }
        public List<DetalleImpuestoCreacionDTO> Impuestos { get; set; } = [];
        public ArticuloDTO ArticuloDTO { get; set; }
        public DateTime? FechaCaducidad { get; set; }
    }
}
