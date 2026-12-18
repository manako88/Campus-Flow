using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusFlow.Core.Bookings;

public class Booking
{
    public int Id { get; set; }

    public string ResourceId { get; set; }

    public string StudentId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime ExpiryTime { get; set; }

    public BookingStatus Status { get; set; }
}
