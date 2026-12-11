namespace WebApplication1.Services
{
    public class PagoGatewayReal : IPagoGateway
    {
        private readonly HttpClient _httpClient;

        public PagoGatewayReal(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public bool ProcesarPago(decimal monto)
        {
            var response = _httpClient
                .PostAsJsonAsync("https://api.pasarela-de-pago.com/procesar", new { monto })
                .GetAwaiter().GetResult();

            return response.IsSuccessStatusCode;
        }
    }
}
