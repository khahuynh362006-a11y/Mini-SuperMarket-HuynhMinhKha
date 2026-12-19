using Badminton.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = BookingRoles.FrontDesk)]
[Route("api/[controller]")]
public sealed class CustomersController(BadmintonDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<CustomerItem>> GetAll(CancellationToken cancellationToken) =>
        await Items().OrderBy(item => item.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerItem>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await Items().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerInput input, CancellationToken cancellationToken)
    {
        var item = new Customer();
        Apply(item, input);
        db.Customers.Add(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có số điện thoại này trong hệ thống." });
        }

        return CreatedAtAction(nameof(Get), new { id = item.Id }, new CustomerItem(item.Id, item.Name, item.Phone));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CustomerInput input, CancellationToken cancellationToken)
    {
        var item = await db.Customers.FindAsync([id], cancellationToken);
        if (item is null)
            return NotFound();

        Apply(item, input);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return Conflict(new { message = "Đã có số điện thoại này trong hệ thống." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = BookingRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await db.Customers.FindAsync([id], cancellationToken);
        if (item is null)
            return NotFound();

        db.Customers.Remove(item);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsReferenceConflict(error))
        {
            return Conflict(new { message = "Khách hàng đã có lịch đặt. Giữ hồ sơ để tra cứu lịch sử." });
        }

        return NoContent();
    }

    private IQueryable<CustomerItem> Items() =>
        db.Customers.AsNoTracking().Select(item => new CustomerItem(item.Id, item.Name, item.Phone));

    private static void Apply(Customer item, CustomerInput input)
    {
        item.Name = input.Name.Trim();
        item.Phone = input.Phone;
    }
}
