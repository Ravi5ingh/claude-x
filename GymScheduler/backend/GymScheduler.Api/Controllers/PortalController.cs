using GymScheduler.Api.Data;
using GymScheduler.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Controllers;

/// <summary>
/// Public, unauthenticated endpoint. The only "security" is that Customer.Id is an
/// unguessable v4 GUID - anyone holding a customer's link can read that customer's
/// status. No JWT required, and this controller must never expose any other customer's
/// data or any trainer-only data (products list, other customers, etc).
/// </summary>
[ApiController]
[Route("api/portal")]
[AllowAnonymous]
public class PortalController : ControllerBase
{
    private readonly AppDbContext _db;

    public PortalController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{customerId:guid}")]
    public async Task<ActionResult<PortalStatusDto>> GetStatus(Guid customerId)
    {
        var customer = await _db.Customers
            .Include(c => c.Sessions)
            .Include(c => c.Payments).ThenInclude(p => p.Product)
            .SingleOrDefaultAsync(c => c.Id == customerId);

        if (customer is null) return NotFound();

        var sessionsPurchased = customer.Payments
            .Where(p => p.Product is not null)
            .Sum(p => p.Product!.SessionCount);

        var dto = new PortalStatusDto(
            Name: customer.Name,
            TotalSessionsAttended: customer.Sessions.Count,
            TotalPaidGbp: customer.Payments.Sum(p => p.AmountGbp),
            SessionsPurchased: sessionsPurchased,
            SessionsRemaining: sessionsPurchased - customer.Sessions.Count,
            Sessions: customer.Sessions
                .OrderByDescending(s => s.Date)
                .Select(s => new PortalSessionDto(s.Date, s.Notes))
                .ToList(),
            Payments: customer.Payments
                .OrderByDescending(p => p.Date)
                .Select(p => new PortalPaymentDto(p.AmountGbp, p.Date, p.Product?.Name))
                .ToList());

        return Ok(dto);
    }
}
