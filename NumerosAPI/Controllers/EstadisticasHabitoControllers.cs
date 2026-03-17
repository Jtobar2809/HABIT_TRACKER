using Microsoft.AspNetCore.Mvc;
using Repository.Interfaces;
using Repository.Modelos;

namespace HabitosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadisticasHabitoController : ControllerBase
    {
        private readonly IEstadisticaHabitoRepository _repo;

        public EstadisticasHabitoController(IEstadisticaHabitoRepository repo)
        {
            _repo = repo;
        }

        // GET api/estadisticashabito
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var estadisticas = await _repo.GetAllAsync();
            return Ok(estadisticas);
        }

        // GET api/estadisticashabito/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item is null)
                return NotFound(new { message = $"Estadística con id={id} no encontrada." });
            return Ok(item);
        }

        // GET api/estadisticashabito/habito/3
        [HttpGet("habito/{id_habito:int}")]
        public async Task<IActionResult> FindByHabito(int id_habito)
        {
            var item = await _repo.FindByHabitoAsync(id_habito);
            if (item is null)
                return NotFound(new { message = $"Estadística para hábito={id_habito} no encontrada." });
            return Ok(item);
        }

        // GET api/estadisticashabito/existe/3
        [HttpGet("existe/{id_habito:int}")]
        public async Task<IActionResult> Exists(int id_habito)
        {
            var exists = await _repo.ExistsAsync(id_habito);
            return Ok(new { id_habito, exists });
        }

        // POST api/estadisticashabito
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] EstadisticaHabito item)
        {
            if (await _repo.ExistsAsync(item.id_habito))
                return Conflict(new { message = $"Ya existe una estadística para el hábito={item.id_habito}." });

            var rows = await _repo.AddAsync(item);
            if (rows == 0)
                return BadRequest(new { message = "No se pudo insertar la estadística." });
            return CreatedAtAction(nameof(GetById), new { id = item.id_estadistica }, item);
        }

        // PUT api/estadisticashabito/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EstadisticaHabito item)
        {
            if (id != item.id_estadistica)
                return BadRequest(new { message = "El id de la URL no coincide con el del cuerpo." });

            var rows = await _repo.UpdateAsync(item);
            if (rows == 0)
                return NotFound(new { message = $"Estadística con id={id} no encontrada." });
            return NoContent();
        }

        // DELETE api/estadisticashabito/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            if (rows == 0)
                return NotFound(new { message = $"Estadística con id={id} no encontrada." });
            return NoContent();
        }
    }
}