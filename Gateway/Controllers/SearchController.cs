using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace Gateway.Controllers
{
    [ApiController]
    [Route("event/[controller]")]
    public class SearchController : ControllerBase
    {
        private static readonly HttpClient client = new HttpClient();

        [HttpGet]
        public async Task<IActionResult> BuscarEventos([FromQuery] string keyword, [FromQuery] string? start_date, [FromQuery] string? end_date)
        {
            string url = $"http://SearchService:8080/event/search?keyword={Uri.EscapeDataString(keyword ?? "")}"; 

            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jsonResponse))
                jsonResponse = "[]";
                
            return Content(jsonResponse, "application/json");
        }
    }
}
