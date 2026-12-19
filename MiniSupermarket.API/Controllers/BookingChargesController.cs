using Badminton.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize(Roles = BookingRoles.FrontDesk)]
[Route("api/bookings/{id:int}")]
public sealed class BookingChargesController(BadmintonDbContext db) : ControllerBase
{
    [HttpPut("services/{serviceId:int}")]
    public async Task<IActionResult> SetService(
        int id, int serviceId, BookingServiceInput input, CancellationToken cancellationToken)
    {
        var booking = await FindBooking(id, cancellationToken);
        if (booking is null)
            return NotFound();
        if (booking.IsCancelled)
            return Conflict(new { message = "Lịch đã hủy. Bạn có thể xem lại các dịch vụ đã ghi nhận." });

        int quantity = input.Quantity!.Value;
        var item = booking.Services.SingleOrDefault(service => service.ServiceId == serviceId);
        if (quantity == (item?.Quantity ?? 0))
            return NoContent();

        var service = await db.Services.FindAsync([serviceId], cancellationToken);
        if (service is null || (!service.IsActive && quantity > (item?.Quantity ?? 0)))
            return BadRequest(new { message = "Chọn dịch vụ đang hoạt động để thêm số lượng." });

        decimal price = item?.UnitPrice ?? service.Price;
        decimal newTotal = booking.Total + price * (quantity - (item?.Quantity ?? 0));
        if (newTotal < booking.Paid)
            return Conflict(new { message = "Hoàn tiền phần chênh lệch trước khi giảm dịch vụ." });

        if (item is null)
            booking.Services.Add(new BookingService { ServiceId = serviceId, Quantity = quantity, UnitPrice = price });
        else if (quantity == 0)
            db.BookingServices.Remove(item);
        else
            item.Quantity = quantity;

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
            return ConcurrentChange();
        }

        return NoContent();
    }

    [HttpPost("payments")]
    public async Task<IActionResult> AddPayment(int id, PaymentInput input, CancellationToken cancellationToken)
    {
        if (input.Amount <= 0 || input.Amount != decimal.Round(input.Amount, 2))
            return BadRequest(new { message = "Nhập số tiền lớn hơn 0, tối đa hai chữ số thập phân." });

        var booking = await FindBooking(id, cancellationToken);
        if (booking is null)
            return NotFound();

        if (input.IsRefund)
        {
            if (input.Amount > booking.Paid)
                return Conflict(new { message = "Số tiền hoàn vượt số tiền đã thu." });
        }
        else
        {
            if (booking.IsCancelled)
                return Conflict(new { message = "Lịch đã hủy. Chỉ có thể ghi nhận hoàn tiền." });
            if (input.Amount > booking.Total - booking.Paid)
                return Conflict(new { message = "Số tiền thu vượt số tiền còn phải thanh toán." });
        }

        var payment = new Payment
        {
            Amount = input.Amount,
            Method = input.Method,
            IsRefund = input.IsRefund,
            RecordedAt = DateTimeOffset.UtcNow
        };
        booking.Payments.Add(payment);
        booking.Revision++;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrentChange();
        }

        return CreatedAtAction(nameof(BookingsController.Get), "Bookings", new { id },
            new PaymentItem(payment.Id, payment.Amount, payment.Method, payment.IsRefund, payment.RecordedAt));
    }

    private Task<Booking?> FindBooking(int id, CancellationToken cancellationToken) =>
        db.Bookings.Include(booking => booking.Services).Include(booking => booking.Payments)
            .SingleOrDefaultAsync(booking => booking.Id == id, cancellationToken);

    private ConflictObjectResult ConcurrentChange() =>
        Conflict(new { message = "Lịch đã được cập nhật ở nơi khác. Hãy tải lại rồi thử lại." });
}
