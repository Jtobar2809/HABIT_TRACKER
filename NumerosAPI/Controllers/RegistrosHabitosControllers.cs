using Microsoft.AspNetCore.Mvc;
using Repository.Interfaces;
using Repository.Modelos;

namespace HabitosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrosHabitoController : ControllerBase
    {
        private readonly IRegistroHabitoRepository _repo;

        public RegistrosHabitoController(IRegistroHabitoRepository repo)
        {
            _repo = repo;
        }

        // GET api/registroshabito
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var registros = await _repo.GetAllAsync();
            return Ok(registros);
        }

        // GET api/registroshabito/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item is null)
                return NotFound(new { message = $"Registro con id={id} no encontrado." });
            return Ok(item);
        }

        // GET api/registroshabito/habito/3
        [HttpGet("habito/{id_habito:int}")]
        public async Task<IActionResult> FindByHabito(int id_habito)
        {
            var registros = await _repo.FindByHabitoAsync(id_habito);
            return Ok(registros);
        }

        // GET api/registroshabito/habito/3/rango?desde=2024-01-01&hasta=2024-12-31
        [HttpGet("habito/{id_habito:int}/rango")]
        public async Task<IActionResult> FindByFechaRango(int id_habito, [FromQuery] DateOnly desde, [FromQuery] DateOnly hasta)
        {
            var registros = await _repo.FindByFechaRangoAsync(id_habito, desde, hasta);
            return Ok(registros);
        }

        // GET api/registroshabito/existe?id_habito=3&fecha=2024-06-01
        [HttpGet("existe")]
        public async Task<IActionResult> Exists([FromQuery] int id_habito, [FromQuery] DateOnly fecha)
        {
            var exists = await _repo.ExistsAsync(id_habito, fecha);
            return Ok(new { id_habito, fecha, exists });
        }

        // POST api/registroshabito
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] RegistroHabito item)
        {
            if (await _repo.ExistsAsync(item.id_habito, item.fecha))
                return Conflict(new { message = $"Ya existe un registro para el hábito={item.id_habito} en la fecha={item.fecha}." });

            var rows = await _repo.AddAsync(item);
            if (rows == 0)
                return BadRequest(new { message = "No se pudo insertar el registro." });
            return CreatedAtAction(nameof(GetById), new { id = item.id_registro }, item);
        }

        // PUT api/registroshabito/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RegistroHabito item)
        {
            if (id != item.id_registro)
                return BadRequest(new { message = "El id de la URL no coincide con el del cuerpo." });

            var rows = await _repo.UpdateAsync(item);
            if (rows == 0)
                return NotFound(new { message = $"Registro con id={id} no encontrado." });
            return NoContent();
        }

        // DELETE api/registroshabito/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            if (rows == 0)
                return NotFound(new { message = $"Registro con id={id} no encontrado." });
            return NoContent();
        }
    }
}