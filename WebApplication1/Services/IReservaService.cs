namespace WebApplication1.Services
{
    public interface IReservaService
    {
        string ReservarCancha(int horas, bool usuarioLogueado, bool horarioDisponible, string medioDePago);
        string ConfirmarReservaConPago(IPagoGateway pagoGateway, decimal monto);
    }
}
