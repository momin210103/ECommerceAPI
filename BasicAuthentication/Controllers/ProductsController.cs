using BasicAuthentication.DTOs;
using BasicAuthentication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BasicAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController: ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        // GET: api/product
        // Public endpoint to retrieve all products, no authorization required
        //[AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<ProductResponseDTO>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }
        // GET: api/product/{id}
        // Requires user to be authenticated (any authentication scheme)
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponseDTO>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { Message = $"Product with Id = {id} not found." });
            return Ok(product);
        }
        // POST: api/product
        // Requires Basic Authentication explicitly
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPost]
        public async Task<ActionResult<ProductResponseDTO>> Create(CreateProductDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdProduct = await _productService.CreateAsync(dto);
            return Ok(createdProduct);
        }
        // PUT: api/product/{id}
        // Requires Basic Authentication explicitly
        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductDTO dto)
        {
            if (id != dto.Id)
                return BadRequest(new { Message = "Id in URL and payload must match." });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var updated = await _productService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound(new { Message = $"Product with Id = {id} not found." });
            return NoContent();
        }
        // DELETE: api/product/{id}
        // Allows anonymous access (no authentication required)
        [AllowAnonymous]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { Message = $"Product with Id = {id} not found." });
            return NoContent();
        }
    }
}
