namespace SchedulingSystem.Models
{
    public sealed class GroupRequest : Request
    {
        public int ComputersNeeded { get; }

        public GroupRequest(Group group, TimeSlot slot, string requesterName, int computersNeeded)
            : base(group, slot, requesterName)
        {
            ComputersNeeded = computersNeeded;
        }

        public override int GetPriority() => Group.Priority;
        public override int GetComputersNeeded() => ComputersNeeded;
    }
}