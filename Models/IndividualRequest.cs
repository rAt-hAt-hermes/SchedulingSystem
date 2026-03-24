namespace SchedulingSystem.Models
{
    public sealed class IndividualRequest : Request
    {
        public IndividualRequest(Group group, TimeSlot slot, string requesterName)
            : base(group, slot, requesterName) { }

        public override int GetPriority() => Group.Priority;
        public override int GetComputersNeeded() => 1;
    }
}