namespace WebApplication1.Services
{
    public interface IPagoGateway
    {
        bool ProcesarPago(decimal monto);
    }
}
