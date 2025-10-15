using Microsoft.AspNetCore.Mvc;
using SerwisHotel.Entities;
using SerwisHotel.Services;

namespace SerwisHotel.Controllers
{
    [ApiController]
    [Route("api/rezerwacje")]
    public class RezerwacjeController : ControllerBase
    {
        private readonly RezerwacjaService _service;

        public RezerwacjeController(RezerwacjaService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Create([FromBody] Rezerwacja r)
        {
            var created = _service.Create(r);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [HttpPatch("{id}/anuluj")]
        public IActionResult Anuluj(int id)
        {
            return _service.Anuluj(id) ? NoContent() : NotFound();
        }
    }
}