using Crm.Api.Data;
using Crm.Api.Models;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "PlusOnly")] // Leads available to Plus plan
public class LeadsController : ControllerBase
{
    private readonly CrmDbContext _db;
    private readonly ITenantContext _tenant;

    public LeadsController(CrmDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Lead>>> Get()
    {
        return await _db.Leads.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Lead>> GetById(Guid id)
    {
        var item = await _db.Leads.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<Lead>> Create(Lead input)
    {
        if (input.Id == Guid.Empty) input.Id = Guid.NewGuid();
        input.TenantId = _tenant.TenantId;
        _db.Leads.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Lead input)
    {
        if (id != input.Id) return BadRequest();
        _db.Entry(input).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _db.Leads.FindAsync(id);
        if (item == null) return NotFound();
        _db.Leads.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
