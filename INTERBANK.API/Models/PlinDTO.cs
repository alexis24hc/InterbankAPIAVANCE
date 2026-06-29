namespace INTERBANK.API.Models
{
    public class PlinearRequest
    {
        public string CuentaCargo { get; set; } // Número de celular origen
        public string CelularDestino { get; set; }
        public decimal Monto { get; set; }
        public string SessionToken { get; set; }
    }

    public class PlinearResponse
    {
        public string IdOperacion { get; set; }
        public string CodigoRespuesta { get; set; } // "00" para éxito
        public string MensajeConfirmacion { get; set; }
        public decimal NuevoSaldo { get; set; }
    }
}