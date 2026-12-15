using Newtonsoft.Json;

namespace TiendaLaLojanita.Models.DTO
{
    public class AlertaStockDTO
    {
        [JsonProperty("idArticulo", Required = Required.Always)]
        public int IdArticulo { get; set; }

        [JsonProperty("nombreArticulo", Required = Required.Always)]
        public string NombreArticulo { get; set; } = null!;

        [JsonProperty("stockDisponible", Required = Required.Always)]
        public decimal StockDisponible { get; set; }

        [JsonProperty("stockMinimo", Required = Required.Always)]
        public int StockMinimo { get; set; }
    }
}
