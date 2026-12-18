using CampusFlow.Core.Bookings;

namespace CampusFlow.Api.DTOs;

public class BookingResponse
{
    public int Id { get; set; }
    public string ResourceId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime ExpiryTime { get; set; }
    public BookingStatus Status { get; set; }
}