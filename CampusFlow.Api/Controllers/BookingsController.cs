using CampusFlow.Core.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace CampusFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService bookingService;

    public BookingsController(BookingService bookingService)
    {
        this.bookingService = bookingService;
    }
    [HttpPost]
    public IActionResult BookResource(string resourceId, string studentId)
    {
        Booking? booking = bookingService.BookResource(resourceId, studentId);

        if (booking == null)
        {
            return BadRequest("Resource is unavailable or already booked.");
        }

        return Ok(booking);
    }
    [HttpPut("{id}/cancel")]
    public IActionResult CancelBooking(int id)
    {
        bool cancelled = bookingService.CancelBooking(id);

        if (!cancelled)
        {
            return NotFound("Booking not found or is no longer active.");
        }

        return Ok("Booking cancelled successfully.");
    }
    [HttpGet]
    public IActionResult GetAllBookings()
    {
        return Ok(bookingService.GetAllBookings());
    }

}
