using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace Gateway.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReservaController : ControllerBase
    {
        private static readonly HttpClient client = new HttpClient();

        [HttpPost]
        public async Task<IActionResult> ReservarEvento([FromQuery] string cliente_id, [FromQuery] string evento_id, [FromQuery] string assentos)
        {
            string url = "http://EventService:8080/reserva";

            Reserva reserva = new Reserva();
            reserva.evento_id = evento_id;
            reserva.cliente_id = cliente_id;

            var assentos_ = assentos.Split(",");
            var list_assentos = new List<string>();
            foreach (string assento in assentos_)
                list_assentos.Add(assento);
            
            reserva.assentos = list_assentos;

            HttpResponseMessage response = await client.PostAsJsonAsync(url, reserva);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();

            return Ok(new { Mensagem = jsonResponse });
        }
    }
}
