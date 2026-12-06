using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchService.Eventos;
using SearchService.Enderecos;
using SearchService.BancoDeDados;
using System.Net.Mime;

namespace SearchService.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {

        [HttpGet("{event_id}")]
        public async Task<IActionResult> GetEvent(int event_id)
        {
            string response = await PostgreDB.GetEventoById(event_id);
            return Content(response, "application/json");
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetEventByName([FromQuery] string? keyword, [FromQuery] string? start_date, [FromQuery] string? end_date)
        {
            string response = await PostgreDB.GetEventoByName(keyword);
            return Content(response, "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            string response = await PostgreDB.GetEventos();
            return Content(response, "application/json");
        }
    }
}
