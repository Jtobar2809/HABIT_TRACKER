using Microsoft.AspNetCore.Mvc;
using Repository.Interfaces;
using Repository.Modelos;

namespace HabitosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _repo;

        public UsuariosController(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        // GET api/usuarios
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _repo.GetAllAsync();
            return Ok(usuarios);
        }

        // GET api/usuarios/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item is null)
                return NotFound(new { message = $"Usuario con id={id} no encontrado." });
            return Ok(item);
        }

        // GET api/usuarios/buscar?email=ejemplo@mail.com
        [HttpGet("buscar")]
        public async Task<IActionResult> FindByEmail([FromQuery] string email)
        {
            var item = await _repo.FindByEmailAsync(email);
            if (item is null)
                return NotFound(new { message = $"Usuario con email={email} no encontrado." });
            return Ok(item);
        }

        // GET api/usuarios/existe?email=ejemplo@mail.com
        [HttpGet("existe")]
        public async Task<IActionResult> Exists([FromQuery] string email)
        {
            var exists = await _repo.ExistsAsync(email);
            return Ok(new { email, exists });
        }

        // POST api/usuarios
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Usuario item)
        {
            if (await _repo.ExistsAsync(item.email!))
                return Conflict(new { message = $"Ya existe un usuario con email={item.email}." });

            var rows = await _repo.AddAsync(item);
            if (rows == 0)
                return BadRequest(new { message = "No se pudo insertar el usuario." });
            return CreatedAtAction(nameof(GetById), new { id = item.id_usuario }, item);
        }

        // PUT api/usuarios/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Usuario item)
        {
            if (id != item.id_usuario)
                return BadRequest(new { message = "El id de la URL no coincide con el del cuerpo." });

            var rows = await _repo.UpdateAsync(item);
            if (rows == 0)
                return NotFound(new { message = $"Usuario con id={id} no encontrado." });
            return NoContent();
        }

        // DELETE api/usuarios/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            if (rows == 0)
                return NotFound(new { message = $"Usuario con id={id} no encontrado." });
            return NoContent();
        }
    }
}