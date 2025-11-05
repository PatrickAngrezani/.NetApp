using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TesteApp.Services;
using TesteApp.DTOs;

namespace TesteApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IProductService svc) : ControllerBase
    {
        private readonly IProductService _svc = svc;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _svc.GetByIdAsync(id);
            if (p is null) return NotFound();
            return Ok(p);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            await _svc.UpdateAsync(id, dto);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}
