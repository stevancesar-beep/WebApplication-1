namespace WebApplication1.Services
{
    public interface IReservaRepository
    {
        void GuardarReserva(string cancha);
        int ContarReservas(string cancha);
    }
}
