using Badminton.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = BookingRoles.FrontDesk)]
[Route("api/bookings")]
public sealed class BookingsController(BadmintonDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<BookingItem>> GetAll([FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        return await db.Bookings.AsNoTracking()
            .Where(booking => booking.PlayDate == date)
            .OrderBy(booking => booking.StartHour).ThenBy(booking => booking.CourtId).ThenBy(booking => booking.Id)
            .Select(booking => new BookingItem(
                booking.Id, booking.CourtId, booking.Court.Name, booking.CustomerId, booking.Customer.Name,
                booking.Customer.Phone, booking.PlayDate, booking.StartHour, booking.CourtRate, booking.IsCancelled,
                booking.Notes,
                booking.CourtRate + (booking.Services.Sum(service => (decimal?)(service.UnitPrice * service.Quantity)) ?? 0m),
                booking.Payments.Sum(payment => (decimal?)(payment.IsRefund ? -payment.Amount : payment.Amount)) ?? 0m))
            .ToListAsync(cancellationToken);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDetail>> Get(int id, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.AsNoTracking()
            .Include(item => item.Court)
            .Include(item => item.Customer)
            .Include(item => item.Services).ThenInclude(item => item.Service)
            .Include(item => item.Payments)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return booking is null ? NotFound() : Ok(ToDetail(booking));
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookingInput input, CancellationToken cancellationToken)
    {
        var court = await db.Courts.FindAsync([input.CourtId], cancellationToken);
        if (court is null || !court.IsActive)
            return BadRequest(new { message = "Chọn sân đang hoạt động." });

        var customer = await db.Customers.FindAsync([input.CustomerId], cancellationToken);
        if (customer is null)
            return BadRequest(new { message = "Khách hàng không tồn tại." });

        var booking = new Booking { CourtRate = court.HourlyRate, Court = court, Customer = customer };
        Apply(booking, input);
        db.Bookings.Add(booking);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return SlotTaken();
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsReferenceConflict(error))
        {
            return Conflict(new { message = "Thông tin sân hoặc khách hàng đã thay đổi. Hãy tải lại." });
        }

        return CreatedAtAction(nameof(Get), new { id = booking.Id }, ToDetail(booking));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookingInput input, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.Include(item => item.Services).Include(item => item.Payments)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (booking is null)
            return NotFound();
        if (booking.IsCancelled)
            return Conflict(new { message = "Lịch đã hủy. Hãy tạo lịch mới." });

        bool moved = booking.CourtId != input.CourtId || booking.PlayDate != input.PlayDate
            || booking.StartHour != input.StartHour;
        if (moved)
        {
            var court = await db.Courts.FindAsync([input.CourtId], cancellationToken);
            if (court is null || !court.IsActive)
                return BadRequest(new { message = "Chọn sân đang hoạt động để đổi lịch." });

            if (booking.CourtId != court.Id)
            {
                booking.CourtRate = court.HourlyRate;
                if (booking.Total < booking.Paid)
                    return Conflict(new { message = "Hoàn tiền phần chênh lệch trước khi đổi sang sân có giá thấp hơn." });
            }
        }

        if (!await db.Customers.AnyAsync(customer => customer.Id == input.CustomerId, cancellationToken))
            return BadRequest(new { message = "Khách hàng không tồn tại." });

        Apply(booking, input);
        booking.Revision++;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrentChange();
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsDuplicate(error))
        {
            return SlotTaken();
        }
        catch (DbUpdateException error) when (DatabaseErrors.IsReferenceConflict(error))
        {
            return Conflict(new { message = "Thông tin sân hoặc khách hàng đã thay đổi. Hãy tải lại." });
        }

        return NoContent();
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.FindAsync([id], cancellationToken);
        if (booking is null)
            return NotFound();
        if (booking.IsCancelled)
            return NoContent();

        booking.IsCancelled = true;
        booking.Revision++;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrentChange();
        }

        return NoContent();
    }

    private static void Apply(Booking booking, BookingInput input)
    {
        booking.CourtId = input.CourtId;
        booking.CustomerId = input.CustomerId;
        booking.PlayDate = input.PlayDate!.Value;
        booking.StartHour = input.StartHour!.Value;
        booking.Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();
    }

    private static BookingDetail ToDetail(Booking booking)
    {
        var summary = new BookingItem(
            booking.Id, booking.CourtId, booking.Court.Name, booking.CustomerId, booking.Customer.Name,
            booking.Customer.Phone, booking.PlayDate, booking.StartHour, booking.CourtRate, booking.IsCancelled,
            booking.Notes, booking.Total, booking.Paid);

        return new BookingDetail(summary,
            booking.Services.OrderBy(service => service.Id).Select(service =>
                new BookingServiceItem(service.ServiceId, service.Service.Name, service.Quantity, service.UnitPrice)).ToList(),
            booking.Payments.OrderBy(payment => payment.Id).Select(payment =>
                new PaymentItem(payment.Id, payment.Amount, payment.Method, payment.IsRefund, payment.RecordedAt)).ToList());
    }

    private ConflictObjectResult SlotTaken() =>
        Conflict(new { message = "Sân đã được đặt trong khung giờ này." });

    private ConflictObjectResult ConcurrentChange() =>
        Conflict(new { message = "Lịch đã được cập nhật ở nơi khác. Hãy tải lại rồi thử lại." });
}
