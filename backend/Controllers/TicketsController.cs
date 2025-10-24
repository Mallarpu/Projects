using Crm.Api.Data;
using Crm.Api.Models;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "PlusOnly")] // Tickets available to Plus plan
public class TicketsController : ControllerBase
{
    private readonly CrmDbContext _db;
    private readonly ITenantContext _tenant;

    public TicketsController(CrmDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ticket>>> Get()
    {
        return await _db.Tickets.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ticket>> GetById(Guid id)
    {
        var item = await _db.Tickets.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(Ticket input)
    {
        if (input.Id == Guid.Empty) input.Id = Guid.NewGuid();
        input.TenantId = _tenant.TenantId;
        _db.Tickets.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Ticket input)
    {
        if (id != input.Id) return BadRequest();
        _db.Entry(input).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _db.Tickets.FindAsync(id);
        if (item == null) return NotFound();
        _db.Tickets.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
