using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CampusFlow.Core.Bookings;

public class BookingManager
{
    private readonly List<Booking> bookings = new List<Booking>();
    private int nextId = 1;

    public void Add(Booking booking)
    {
        booking.Id = nextId;
        nextId++;

        bookings.Add(booking);
    }

    public Booking? GetById(int id)
    {
        return bookings.FirstOrDefault(booking => booking.Id == id);
    }

    public List<Booking> GetAll()
    {
        return bookings;
    }

    public bool Remove(int id)
    {
        Booking? booking = GetById(id);

        if (booking == null)
        {
            return false;
        }

        bookings.Remove(booking);
        return true;
    }
   
}
