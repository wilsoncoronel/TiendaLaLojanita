using Newtonsoft.Json;

namespace TiendaLaLojanita.Models.DTO
{
    public class ResumenAlertasInventarioDTO
    {
        [JsonProperty("totalStockBajo", Required = Required.Always)]
        public int TotalStockBajo { get; set; }

        [JsonProperty("totalProximosACaducar", Required = Required.Always)]
        public int TotalProximosACaducar { get; set; }

        [JsonProperty("totalCaducados", Required = Required.Always)]
        public int TotalCaducados { get; set; }

        [JsonProperty("stockBajo", Required = Required.Always)]
        public List<AlertaStockDTO> StockBajo { get; set; } = null!;

        [JsonProperty("proximosACaducar", Required = Required.Always)]
        public List<AlertaCaducidadDTO> ProximosACaducar { get; set; } = null!;

        [JsonProperty("caducados", Required = Required.Always)]
        public List<AlertaCaducidadDTO> Caducados { get; set; } = null!;
    }
}
