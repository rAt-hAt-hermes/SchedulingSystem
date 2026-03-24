using System.Collections.Generic;

namespace SchedulingSystem.Models
{
    public sealed class Schedule
    {
        public List<Booking> Bookings { get; } = new List<Booking>();
        public int TotalComputers { get; set; }

        public void AddBooking(Booking booking)
        {
            Bookings.Add(booking);
        }

        public void RemoveBooking(Booking booking)
        {
            Bookings.Remove(booking);
        }

        public List<Conflict> GetConflicts()
        {
            var conflicts = new List<Conflict>();

            for (int i = 0; i < Bookings.Count; i++)
            {
                for (int j = i + 1; j < Bookings.Count; j++)
                {
                    var booking1 = Bookings[i];
                    var booking2 = Bookings[j];

                    if (booking1.Request.Slot.OverlapsWith(booking2.Request.Slot))
                    {
                        int needed1 = booking1.Request.GetComputersNeeded();
                        int needed2 = booking2.Request.GetComputersNeeded();

                        if (needed1 + needed2 > TotalComputers)
                        {
                            conflicts.Add(new Conflict(booking1, booking2));
                        }
                    }
                }
            }

            return conflicts;
        }

        public void Clear()
        {
            Bookings.Clear();
        }
    }
}