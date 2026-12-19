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
public sealed class ServicesController(BadmintonDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<ServiceItem>> GetAll(CancellationToken cancellationToken) =>
        await Items().OrderBy(item => item.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceItem>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await Items().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = BookingRoles.CatalogManagers)]
    public async Task<IActionResult> Create(ServiceInput input, CancellationToken cancellationToken)
    {
        var item = new CourtService();
        Apply(item, input);
        db.Services.Add(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có tên dịch vụ này trong hệ thống." });
        }

        return CreatedAtAction(nameof(Get), new { id = item.Id }, new ServiceItem(item.Id, item.Name, item.Price, item.IsActive));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = BookingRoles.CatalogManagers)]
    public async Task<IActionResult> Update(int id, ServiceInput input, CancellationToken cancellationToken)
    {
        var item = await db.Services.FindAsync([id], cancellationToken);
        if (item is null)
            return NotFound();

        Apply(item, input);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có tên dịch vụ này trong hệ thống." });
        }

        return NoContent();
    }

    private IQueryable<ServiceItem> Items() =>
        db.Services.AsNoTracking().Select(item => new ServiceItem(item.Id, item.Name, item.Price, item.IsActive));

    private static void Apply(CourtService item, ServiceInput input)
    {
        item.Name = input.Name.Trim();
        item.Price = decimal.Round(input.Price, 2);
        item.IsActive = input.IsActive;
    }
}
