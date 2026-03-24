using System.Collections.Generic;
using System.Linq;
using SchedulingSystem.Models;

namespace SchedulingSystem.Controllers
{
    public sealed class SchedulerService
    {
        private readonly Schedule _schedule;

        public SchedulerService(Schedule schedule)
        {
            _schedule = schedule;
        }

        public void ProcessRequests(List<Request> requests)
        {
            var sorted = requests.OrderByDescending(r => r.GetPriority()).ToList();
            foreach (var req in sorted)
            {
                var booking = new Booking(req);
                _schedule.AddBooking(booking);
            }
        }

        public List<Conflict> GetConflicts() => _schedule.GetConflicts();

        public void ResolveConflict(Booking winner, Booking loser)
        {
            _schedule.RemoveBooking(loser);
            winner.IsConfirmed = true;
        }
    }
}