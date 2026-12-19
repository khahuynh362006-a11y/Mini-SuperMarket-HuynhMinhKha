using Badminton.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = BookingRoles.Staff)]
[Route("api/[controller]")]
public sealed class CourtsController(BadmintonDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<CourtItem>> GetAll(CancellationToken cancellationToken) =>
        await Items().OrderBy(item => item.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourtItem>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await Items().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = BookingRoles.CatalogManagers)]
    public async Task<IActionResult> Create(CourtInput input, CancellationToken cancellationToken)
    {
        var item = new Court();
        Apply(item, input);
        db.Courts.Add(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có tên sân này trong hệ thống." });
        }

        return CreatedAtAction(nameof(Get), new { id = item.Id }, new CourtItem(item.Id, item.Name, item.HourlyRate, item.IsActive));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = BookingRoles.CatalogManagers)]
    public async Task<IActionResult> Update(int id, CourtInput input, CancellationToken cancellationToken)
    {
        var item = await db.Courts.FindAsync([id], cancellationToken);
        if (item is null)
            return NotFound();

        Apply(item, input);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có tên sân này trong hệ thống." });
        }

        return NoContent();
    }

    private IQueryable<CourtItem> Items() =>
        db.Courts.AsNoTracking().Select(item => new CourtItem(item.Id, item.Name, item.HourlyRate, item.IsActive));

    private static void Apply(Court item, CourtInput input)
    {
        item.Name = input.Name.Trim();
        item.HourlyRate = decimal.Round(input.HourlyRate, 2);
        item.IsActive = input.IsActive;
    }
}
