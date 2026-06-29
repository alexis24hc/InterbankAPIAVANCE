using INTERBANK.API.Models;
using System;

namespace INTERBANK.API.Services
{
    public class PlinService : IPlinService
    {
        public PlinearResponse ProcesarPlin(PlinearRequest request)
        {
            // Lógica simulada de éxito
            return new PlinearResponse
            {
                IdOperacion = "PLIN-" + Guid.NewGuid().ToString().Substring(0, 8),
                CodigoRespuesta = "00",
                MensajeConfirmacion = $"Transferencia de S/{request.Monto} enviada a {request.CelularDestino} exitosamente.",
                NuevoSaldo = 1499.00m
            };
        }
    }
}