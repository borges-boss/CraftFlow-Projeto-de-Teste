using ArtCraftAPI.DTOs;
using ArtCraftAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArtCraftAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredienteController : ControllerBase
    {
        private readonly IIngredienteService _service;

        public IngredienteController(IIngredienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngredienteDTO>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IngredienteDTO>> GetById(int id)
        {
            var ingrediente = await _service.GetByIdAsync(id);

            if (ingrediente == null)
                return NotFound();

            return Ok(ingrediente);
        }

        [HttpPost]
        public async Task<ActionResult<IngredienteDTO>> Create([FromBody] IngredienteDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ingrediente = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = ingrediente.Id }, ingrediente);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<IngredienteDTO>> Update(int id, [FromBody] IngredienteDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ingrediente = await _service.UpdateAsync(id, dto);

            if (ingrediente == null)
                return NotFound();

            return Ok(ingrediente);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}