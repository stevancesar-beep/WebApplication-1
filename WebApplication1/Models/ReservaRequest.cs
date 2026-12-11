namespace WebApplication1.Models
{
    public class ReservaRequest
    {
        public int Horas { get; set; }
        public bool UsuarioLogueado { get; set; }
        public bool HorarioDisponible { get; set; }
        public string MedioDePago { get; set; } = string.Empty;
    }
}
