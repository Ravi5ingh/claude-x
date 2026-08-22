using GymScheduler.Api.Data;
using GymScheduler.Api.Dtos;
using GymScheduler.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = "Trainer")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    private static ProductDto ToDto(Product p) => new(p.Id, p.Name, p.SessionCount, p.PriceGbp, p.IsActive, p.CreatedAt);

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        var products = await _db.Products.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return Ok(products.Select(ToDto));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        return Ok(ToDto(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            SessionCount = request.SessionCount,
            PriceGbp = request.PriceGbp,
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Update(Guid id, UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        product.Name = request.Name;
        product.SessionCount = request.SessionCount;
        product.PriceGbp = request.PriceGbp;
        product.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        return Ok(ToDto(product));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        // Soft delete: keep history intact for any payments that reference it.
        product.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
