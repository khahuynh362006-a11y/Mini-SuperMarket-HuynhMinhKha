using Badminton.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = BookingRoles.Admin)]
[Route("api/reports")]
public sealed class ReportsController(BadmintonDbContext db) : ControllerBase
{
    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueReport>> GetRevenue(
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        if (from is not { } start || to is not { } end || start > end ||
            start == DateOnly.MinValue || end == DateOnly.MaxValue)
        {
            return BadRequest(new { message = "Chọn khoảng ngày hợp lệ để xem báo cáo." });
        }

        var fromTime = new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), BookingTime.VietnamOffset);
        var untilTime = new DateTimeOffset(end.AddDays(1).ToDateTime(TimeOnly.MinValue), BookingTime.VietnamOffset);
        var payments = await (
            from payment in db.Payments.AsNoTracking()
            join booking in db.Bookings on payment.BookingId equals booking.Id
            where payment.RecordedAt >= fromTime && payment.RecordedAt < untilTime
            orderby payment.RecordedAt descending, payment.Id descending
            select new ReportPayment(payment.Id, booking.Id, booking.Court.Name, booking.Customer.Name,
                payment.Amount, payment.Method, payment.IsRefund, payment.RecordedAt)
        ).ToListAsync(cancellationToken);

        var courts = await db.Bookings.AsNoTracking()
            .Where(booking => booking.PlayDate >= start && booking.PlayDate <= end)
            .GroupBy(booking => booking.Court.Name)
            .Select(group => new
            {
                Court = group.Key,
                Booked = group.Count(booking => !booking.IsCancelled),
                Cancelled = group.Count(booking => booking.IsCancelled)
            })
            .OrderByDescending(row => row.Booked).ThenBy(row => row.Court)
            .Select(row => new CourtUsage(row.Court, row.Booked, row.Cancelled))
            .ToListAsync(cancellationToken);

        return Ok(new RevenueReport(payments, courts));
    }
}
