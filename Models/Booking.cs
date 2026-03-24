using System.Collections.Generic;

namespace SchedulingSystem.Models
{
    public sealed class Booking
    {
        public Request Request { get; }
        public List<Computer> AssignedComputers { get; }
        public bool IsConfirmed { get; set; }

        public Booking(Request request)
        {
            Request = request;
            AssignedComputers = new List<Computer>();
            IsConfirmed = false;
        }

        public List<Computer> GetComputers() => AssignedComputers;
    }
}