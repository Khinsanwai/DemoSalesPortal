using DemoSalesPortal.Authorization;
using DemoSalesPortal.Models;
using DemoSalesPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoSalesPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Get all products - requires Product:List scope
    /// </summary>
    [HttpGet]
    [RequireScope(ProductScopes.List)]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        return Ok(products);
    }

    /// <summary>
    /// Get product by ID - requires Product:Read scope
    /// </summary>
    [HttpGet("{id}")]
    [RequireScope(ProductScopes.Read)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    /// <summary>
    /// Create a new product - requires Product:Write scope
    /// </summary>
    [HttpPost]
    [RequireScope(ProductScopes.Write)]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _productService.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, created);
    }

    /// <summary>
    /// Update a product - requires Product:Write scope
    /// </summary>
    [HttpPut("{id}")]
    [RequireScope(ProductScopes.Write)]
    public async Task<IActionResult> Update(int id, [FromBody] Product product)
    {
        if (id != product.ProductId)
            return BadRequest("Product ID mismatch");

        var existing = await _productService.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        var updated = await _productService.UpdateAsync(product);
        return Ok(updated);
    }

    /// <summary>
    /// Delete a product - requires Product:Delete scope
    /// </summary>
    [HttpDelete("{id}")]
    [RequireScope(ProductScopes.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
