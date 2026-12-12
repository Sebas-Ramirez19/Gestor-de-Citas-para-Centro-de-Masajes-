using Gestion_de_Citas.Application.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_De_Citas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly IPagoService _service;

        public PagosController(IPagoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("cita/{citaId}")]
        public async Task<IActionResult> GetByCita(int citaId)
        {
            try { return Ok(await _service.GetByCitaAsync(citaId)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            try { return Ok(await _service.GetByIdAsync(Id)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreatePagoDto dto)
        {
            try { return Ok(await _service.AddAsync(dto)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(int Id, UpdatePagoDto dto)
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