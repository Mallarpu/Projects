using Crm.Api.Data;
using Crm.Api.Models;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "PlusOnly")] // Opportunities available to Plus plan
public class OpportunitiesController : ControllerBase
{
    private readonly CrmDbContext _db;
    private readonly ITenantContext _tenant;

    public OpportunitiesController(CrmDbContext db, ITenantContext tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Opportunity>>> Get()
    {
        return await _db.Opportunities.AsNoTracking().ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Opportunity>> GetById(Guid id)
    {
        var item = await _db.Opportunities.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<Opportunity>> Create(Opportunity input)
    {
        if (input.Id == Guid.Empty) input.Id = Guid.NewGuid();
        input.TenantId = _tenant.TenantId;
        _db.Opportunities.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Opportunity input)
    {
        if (id != input.Id) return BadRequest();
        _db.Entry(input).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _db.Opportunities.FindAsync(id);
        if (item == null) return NotFound();
        _db.Opportunities.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
