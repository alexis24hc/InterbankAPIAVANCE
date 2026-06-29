using INTERBANK.API.Models;

namespace INTERBANK.API.Services
{
    public class TarjetaService : ITarjetaService
    {
        public BloqueoTarjetaResponse BloquearTarjeta(BloqueoTarjetaRequest request)
        {
            // Simulamos el bloqueo definitivo (Mock)
            return new BloqueoTarjetaResponse
            {
                CodigoRespuesta = "00",
                MensajeConfirmacion = $"La tarjeta {request.IdTarjeta} ha sido bloqueada por motivo de: {request.MotivoBloqueo}.",
                EstadoTarjeta = "Inactiva"
            };
        }
    }
}