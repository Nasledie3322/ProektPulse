using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Product;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] ProductQueryDto query)
        {
            var result = await _service.Get(query);
            return Ok(ApiResponse.Ok(result));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetById(id);
            if (product == null) return NotFound();
            return Ok(ApiResponse.Ok(product));
        }

        [Authorize(Roles = Roles.AdminOrManager)]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse.Ok(created));
        }

        [Authorize(Roles = Roles.AdminOrManager)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            var result = await _service.Update(id, dto);
            if (result == null) return NotFound();

            return Ok(ApiResponse.Ok(result));
        }

        [Authorize(Roles = Roles.AdminOrManager)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.Delete(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}
