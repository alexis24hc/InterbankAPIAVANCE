namespace INTERBANK.API.Models
{
    public class BloqueoTarjetaRequest
    {
        public string IdTarjeta { get; set; }
        public string SessionToken { get; set; }
        public string MotivoBloqueo { get; set; }
    }

    public class BloqueoTarjetaResponse
    {
        public string CodigoRespuesta { get; set; }
        public string MensajeConfirmacion { get; set; }
        public string EstadoTarjeta { get; set; }
    }
}