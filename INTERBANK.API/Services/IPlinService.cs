using INTERBANK.API.Models;

namespace INTERBANK.API.Services
{
    public interface IPlinService
    {
        PlinearResponse ProcesarPlin(PlinearRequest request);
    }
}