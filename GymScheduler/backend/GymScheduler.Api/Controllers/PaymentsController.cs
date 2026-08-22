using GymScheduler.Api.Data;
using GymScheduler.Api.Dtos;
using GymScheduler.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize(Roles = "Trainer")]
public class PaymentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PaymentsController(AppDbContext db)
    {
        _db = db;
    }

    private static PaymentDto ToDto(Payment p) => new(p.Id, p.CustomerId, p.Customer?.Name ?? "", p.ProductId, p.Product?.Name, p.AmountGbp, p.Date, p.Notes);

    [HttpGet]
    public async Task<ActionResult<List<PaymentDto>>> GetAll([FromQuery] Guid? customerId)
    {
        var query = _db.Payments.Include(p => p.Customer).Include(p => p.Product).AsQueryable();
        if (customerId is not null) query = query.Where(p => p.CustomerId == customerId);
        var payments = await query.OrderByDescending(p => p.Date).ToListAsync();
        return Ok(payments.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create(CreatePaymentRequest request)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId);
        if (!customerExists) return BadRequest(new { message = "Customer not found." });

        if (request.ProductId is not null)
        {
            var productExists = await _db.Products.AnyAsync(p => p.Id == request.ProductId);
            if (!productExists) return BadRequest(new { message = "Product not found." });
        }

        var payment = new Payment
        {
            CustomerId = request.CustomerId,
            ProductId = request.ProductId,
            AmountGbp = request.AmountGbp,
            Date = request.Date,
            Notes = request.Notes,
        };
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        await _db.Entry(payment).Reference(p => p.Customer).LoadAsync();
        if (payment.ProductId is not null) await _db.Entry(payment).Reference(p => p.Product).LoadAsync();

        return CreatedAtAction(nameof(GetAll), null, ToDto(payment));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return NotFound();

        _db.Payments.Remove(payment);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
