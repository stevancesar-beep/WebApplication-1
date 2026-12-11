using WebApplication1.Services;
namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void ReservarCancha_DatosValidos_DevuelveConfirmada()
        {
            // Arrange
            var servicio = new ReservaService();

            // Act
            var resultado = servicio.ReservarCancha(2, true, true, "tarjeta");

            // Assert
            Assert.Equal("Reserva confirmada", resultado);
        }

        [Fact]
        public void ReservarCancha_HorasFueraDeRango_DevuelveError()
        {
            // Arrange
            var servicio = new ReservaService();

            // Act
            var resultado = servicio.ReservarCancha(5, true, true, "tarjeta");

            // Assert
            Assert.Equal("Error: cantidad de horas invalida", resultado);
        }

        [Fact]
        public void ReservarCancha_UsuarioNoLogueado_DevuelveError()
        {
            var servicio = new ReservaService();
            var resultado = servicio.ReservarCancha(2, false, true, "tarjeta");
            Assert.Equal("Error: sesion no iniciada", resultado);
        }

        [Fact]
        public void ReservarCancha_HorarioNoDisponible_DevuelveError()
        {
            var servicio = new ReservaService();
            var resultado = servicio.ReservarCancha(2, true, false, "tarjeta");
            Assert.Equal("Error: horario no disponible", resultado);
        }

        [Fact]
        public void ReservarCancha_MedioDePagoInvalido_DevuelveError()
        {
            var servicio = new ReservaService();
            var resultado = servicio.ReservarCancha(2, true, true, "criptomoneda");
            Assert.Equal("Error: medio de pago invalido", resultado);
        }
    }
}
