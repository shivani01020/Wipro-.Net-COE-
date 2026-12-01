using EventManagement.Application.Bookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost("{eventId}")]
    public async Task<IActionResult> CreateBooking(int eventId)
    {
        try
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var booking = await _bookingService
                .CreateBookingAsync(eventId, userId);

            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{bookingId}/cancel")]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var cancelled = await _bookingService
            .CancelBookingAsync(bookingId, userId);

        if (!cancelled)
        {
            return NotFound(new
            {
                message = "Booking not found or already cancelled."
            });
        }

        return Ok(new
        {
            message = "Booking cancelled successfully."
        });
    }

    [HttpGet("my-bookings")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var bookings = await _bookingService
            .GetUserBookingsAsync(userId);

        return Ok(bookings);
    }

    [HttpGet("event/{eventId}")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> GetEventBookings(int eventId)
{
    var bookings = await _bookingService.GetEventBookingsAsync(eventId);
    return Ok(bookings);
}

[HttpPut("{bookingId}/attendance")]
[Authorize(Roles = "Event Organiser,Super Admin")]
public async Task<IActionResult> MarkAttendance(int bookingId)
{
    var result = await _bookingService.MarkAttendanceAsync(bookingId);

    if (!result)
    {
        return BadRequest(new
        {
            message = "Booking not found or is not confirmed."
        });
    }

    return Ok(new
    {
        message = "Attendance marked successfully."
    });
}
}