using ArtCraftAPI.DTOs;
using ArtCraftAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArtCraftAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReceitaController : ControllerBase
    {
        private readonly IReceitaService _service;

        public ReceitaController(IReceitaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReceitaDTO>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReceitaDTO>> GetById(int id)
        {
            var receita = await _service.GetByIdAsync(id);

            if (receita == null)
                return NotFound();

            return Ok(receita);
        }

        [HttpPost]
        public async Task<ActionResult<ReceitaDTO>> Create([FromBody] ReceitaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var receita = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = receita.Id }, receita);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ReceitaDTO>> Update(int id, [FromBody] ReceitaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var receita = await _service.UpdateAsync(id, dto);

            if (receita == null)
                return NotFound();

            return Ok(receita);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}