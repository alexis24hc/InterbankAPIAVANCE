using INTERBANK.API.Models;

namespace INTERBANK.API.Services
{
    public interface ITarjetaService
    {
        BloqueoTarjetaResponse BloquearTarjeta(BloqueoTarjetaRequest request);
    }
}