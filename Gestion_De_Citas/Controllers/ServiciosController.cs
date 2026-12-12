using Gestion_de_Citas.Application.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_De_Citas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiciosController : ControllerBase
    {
        private readonly IServicioService _service;

        public ServiciosController(IServicioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            try { return Ok(await _service.GetByIdAsync(Id)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateServicioDto dto)
        {
            try { return Ok(await _service.AddAsync(dto)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(int Id, UpdateServicioDto dto)
        {
            if (Id != dto.Id) return BadRequest("El Id de la ruta no coincide con el del cuerpo.");

            try { return Ok(await _service.UpdateAsync(dto)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            try { await _service.DeleteAsync(Id); return NoContent(); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
    }
}