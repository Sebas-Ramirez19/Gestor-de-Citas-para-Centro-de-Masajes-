using Gestion_de_Citas.Application.Contract;
using Gestion_de_Citas.Application.Services;
using Gestion_De_Citas.Application.Dtos.Citas;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_De_Citas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ICitaService _service;

        public CitasController(ICitaService service)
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
        public async Task<IActionResult> Add(CreateCitaDto dto)
        {
            try { return Ok(await _service.AddAsync(dto)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(int Id, UpdateCItaDto dto)
        {
            if (Id != dto.Id) return BadRequest("El Id de la ruta no coincide con el del cuerpo.");

            try { return Ok(await _service.UpdateAsync(dto)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}