using CampusFlow.Api.DTOs;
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
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult BookResource([FromBody] CreateBookingRequest request) { 
        Booking? booking = bookingService.BookResource(
            request.ResourceId,
            request.StudentId);

        if (booking == null)
        {
            return BadRequest("Resource is unavailable or already booked.");
        }

        return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, ToResponse(booking));
    }
    [HttpPut("{id}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(typeof(List<BookingResponse>), StatusCodes.Status200OK)]
    public IActionResult GetAllBookings()
    {
        return Ok(bookingService.GetAllBookings().Select(ToResponse).ToList());
    }
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetBookingById(int id)
    {
        Booking? booking = bookingService.GetBookingById(id);

        if (booking == null)
        {
            return NotFound("Booking not found.");
        }

        return Ok(ToResponse(booking));
    }
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteBooking(int id)
    {
        bool deleted = bookingService.DeleteBooking(id);

        if (!deleted)
        {
            return NotFound("Booking not found.");
        }

        return NoContent();
    }
    private static BookingResponse ToResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            ResourceId = booking.ResourceId,
            StudentId = booking.StudentId,
            StartTime = booking.StartTime,
            ExpiryTime = booking.ExpiryTime,
            Status = booking.Status
        };
    }
}
