using GymScheduler.Api.Data;
using GymScheduler.Api.Dtos;
using GymScheduler.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Controllers;

[ApiController]
[Route("api/sessions")]
[Authorize(Roles = "Trainer")]
public class SessionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SessionsController(AppDbContext db)
    {
        _db = db;
    }

    private static GymSessionDto ToDto(GymSession s) => new(s.Id, s.CustomerId, s.Customer?.Name ?? "", s.Date, s.Notes);

    [HttpGet]
    public async Task<ActionResult<List<GymSessionDto>>> GetAll([FromQuery] Guid? customerId)
    {
        var query = _db.GymSessions.Include(s => s.Customer).AsQueryable();
        if (customerId is not null) query = query.Where(s => s.CustomerId == customerId);
        var sessions = await query.OrderByDescending(s => s.Date).ToListAsync();
        return Ok(sessions.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<GymSessionDto>> Create(CreateSessionRequest request)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId);
        if (!customerExists) return BadRequest(new { message = "Customer not found." });

        var session = new GymSession
        {
            CustomerId = request.CustomerId,
            Date = request.Date,
            Notes = request.Notes,
        };
        _db.GymSessions.Add(session);
        await _db.SaveChangesAsync();

        await _db.Entry(session).Reference(s => s.Customer).LoadAsync();
        return CreatedAtAction(nameof(GetAll), null, ToDto(session));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var session = await _db.GymSessions.FindAsync(id);
        if (session is null) return NotFound();

        _db.GymSessions.Remove(session);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
