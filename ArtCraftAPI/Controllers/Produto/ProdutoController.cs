using ArtCraftAPI.Controllers.Produto.ArtCraftAPI.Services;
using ArtCraftAPI.DTOs;
using ArtCraftAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArtCraftAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutoController(IProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProdutoDTO>> GetById(int id)
        {
            var produto = await _service.GetByIdAsync(id);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<ProdutoDTO>> Create([FromBody] ProdutoDTO dto)
        {
            var produto = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }

        [HttpPut]
        public async Task<ActionResult<ProdutoDTO>> Update(ProdutoDTO dto)
        {
            var produto = await _service.UpdateAsync(dto);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id:int}/ativar")]
        public async Task<IActionResult> Ativar(int id)
        {
            var success = await _service.AtivarAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("{id:int}/desativar")]
        public async Task<IActionResult> Desativar(int id)
        {
            var success = await _service.DesativarAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}