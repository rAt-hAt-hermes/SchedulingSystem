using System;

namespace SchedulingSystem.Models
{
    public abstract class Request
    {
        public string Id { get; } = Guid.NewGuid().ToString().Substring(0, 8);
        public Group Group { get; }
        public TimeSlot Slot { get; }
        public string RequesterName { get; }

        protected Request(Group group, TimeSlot slot, string requesterName)
        {
            Group = group;
            Slot = slot;
            RequesterName = requesterName;
        }

        public abstract int GetPriority();
        public abstract int GetComputersNeeded();
    }
}