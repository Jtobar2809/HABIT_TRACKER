using Microsoft.AspNetCore.Mvc;
using Repository.Interfaces;
using Repository.Modelos;

namespace HabitosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabitosController : ControllerBase
    {
        private readonly IHabitoRepository _repo;

        public HabitosController(IHabitoRepository repo)
        {
            _repo = repo;
        }

        // GET api/habitos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var habitos = await _repo.GetAllAsync();
            return Ok(habitos);
        }

        // GET api/habitos/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item is null)
                return NotFound(new { message = $"Hábito con id={id} no encontrado." });
            return Ok(item);
        }

        // GET api/habitos/usuario/3
        [HttpGet("usuario/{id_usuario:int}")]
        public async Task<IActionResult> FindByUsuario(int id_usuario)
        {
            var habitos = await _repo.FindByUsuarioAsync(id_usuario);
            return Ok(habitos);
        }

        // GET api/habitos/usuario/3/activos?activo=1
        [HttpGet("usuario/{id_usuario:int}/activos")]
        public async Task<IActionResult> FindByActivo(int id_usuario, [FromQuery] int activo = 1)
        {
            var habitos = await _repo.FindByActivoAsync(id_usuario, activo);
            return Ok(habitos);
        }

        // POST api/habitos
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Habito item)
        {
            var rows = await _repo.AddAsync(item);
            if (rows == 0)
                return BadRequest(new { message = "No se pudo insertar el hábito." });
            return CreatedAtAction(nameof(GetById), new { id = item.id_habito }, item);
        }

        // PUT api/habitos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Habito item)
        {
            if (id != item.id_habito)
                return BadRequest(new { message = "El id de la URL no coincide con el del cuerpo." });

            var rows = await _repo.UpdateAsync(item);
            if (rows == 0)
                return NotFound(new { message = $"Hábito con id={id} no encontrado." });
            return NoContent();
        }

        // DELETE api/habitos/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            if (rows == 0)
                return NotFound(new { message = $"Hábito con id={id} no encontrado." });
            return NoContent();
        }
    }
}