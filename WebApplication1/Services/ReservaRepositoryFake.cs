namespace WebApplication1.Services
{
    public class ReservaRepositoryFake : IReservaRepository
    {
        private readonly List<string> _reservas = new List<string>();

        public void GuardarReserva(string cancha)
        {
            _reservas.Add(cancha);
        }

        public int ContarReservas(string cancha)
        {
            int contador = 0;
            foreach (var r in _reservas)
            {
                if (r == cancha)
                    contador++;
            }
            return contador;
        }
    }
}
