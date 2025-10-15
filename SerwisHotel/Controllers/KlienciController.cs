using Microsoft.AspNetCore.Mvc;
using SerwisHotel.Entities;
using SerwisHotel.Services;

namespace SerwisHotel.Controllers
{
    [ApiController]
    [Route("api/klienci")]
    public class KlienciController : ControllerBase
    {
        private readonly KlientService _service;

        public KlienciController(KlientService service) => _service = service;

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var klient = _service.GetById(id);
            return klient == null ? NotFound() : Ok(klient);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Klient klient)
        {
            var created = _service.Create(klient);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _service.Delete(id) ? NoContent() : NotFound();
        }
    }
}