using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CampusFlow.Core.Resources;

namespace CampusFlow.Core.Bookings;

public class BookingService
{
    private readonly BookingManager bookingManager;
    private readonly object bookingLock = new object();
   
    private readonly ResourceCatalog resourceCatalog;

    public BookingService(
     BookingManager bookingManager,
     ResourceCatalog resourceCatalog)
    {
        this.bookingManager = bookingManager;
        this.resourceCatalog = resourceCatalog;
    }
    private Booking CreateBooking(string resourceId, string studentId)
    {
        DateTime startTime = DateTime.UtcNow;

        return new Booking
        {
            ResourceId = resourceId,
            StudentId = studentId,
            StartTime = startTime,
            ExpiryTime = startTime.AddMinutes(15),
            Status = BookingStatus.Active
        }; 
    }
    private void ExpireOldBookings()
    {
        DateTime now = DateTime.UtcNow;

        foreach (Booking booking in bookingManager.GetAll())
        {
            if (booking.Status == BookingStatus.Active &&
                booking.ExpiryTime <= now)
            {
                booking.Status = BookingStatus.Expired;
            }
        }
    }
    private bool HasActiveBooking(string resourceId)
    {
        return bookingManager.GetAll().Any(booking =>
            booking.ResourceId == resourceId &&
            booking.Status == BookingStatus.Active &&
            booking.ExpiryTime > DateTime.UtcNow
        );
    }
    public Booking? BookResource(string resourceId, string studentId)
    {
        Resource? resource = resourceCatalog.Manager.Get(resourceId);

        if (resource == null || resource.Status != ResourceStatus.Available)
        {
            return null;
        }
        lock (bookingLock)
        {
            ExpireOldBookings();

            if (HasActiveBooking(resourceId))
            {
                return null;
            }

            Booking booking = CreateBooking(resourceId, studentId);

            bookingManager.Add(booking);

            return booking;
        }

    }
    public bool CancelBooking(int bookingId)
    {
        lock (bookingLock)
        {
            ExpireOldBookings();

            Booking? booking = bookingManager.GetById(bookingId);

            if (booking == null || booking.Status != BookingStatus.Active)
            {
                return false;
            }

            booking.Status = BookingStatus.Cancelled;

            return true;
        }
    }
    public List<Booking> GetAllBookings()
    {
        lock (bookingLock)
        {
            ExpireOldBookings();
            return bookingManager.GetAll();
        }
    }
    public Booking? GetBookingById(int id)
    {
        lock (bookingLock)
        {
            ExpireOldBookings();
            return bookingManager.GetById(id);
        }
    }
    public bool DeleteBooking(int id)
    {
        lock (bookingLock)
        {
            return bookingManager.Remove(id);
        }
    }
}
