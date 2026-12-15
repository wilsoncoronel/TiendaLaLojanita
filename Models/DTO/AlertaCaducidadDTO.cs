using Newtonsoft.Json;

namespace TiendaLaLojanita.Models.DTO
{
    public class AlertaCaducidadDTO
    {
        [JsonProperty("idArticulo", Required = Required.Always)]
        public int IdArticulo { get; set; }

        [JsonProperty("nombreArticulo", Required = Required.Always)]
        public string NombreArticulo { get; set; } = null!;

        [JsonProperty("idLote", Required = Required.Always)]
        public int IdLote { get; set; }

        [JsonProperty("numeroLote")]
        public string? NumeroLote { get; set; }

        [JsonProperty("cantidadDisponible", Required = Required.Always)]
        public decimal CantidadDisponible { get; set; }

        [JsonProperty("fechaExpiracion", Required = Required.Always)]
        public DateTime FechaExpiracion { get; set; }

        [JsonProperty("diasRestantes", Required = Required.Always)]
        public int DiasRestantes { get; set; }
    }
}
