namespace SchedulingSystem.Models
{
    public sealed class Conflict
    {
        public Booking Booking1 { get; }
        public Booking Booking2 { get; }

        public Conflict(Booking booking1, Booking booking2)
        {
            Booking1 = booking1;
            Booking2 = booking2;
        }

        public override string ToString() =>
            $"Конфликт: {Booking1.Request.Group.Name} vs {Booking2.Request.Group.Name} " +
            $"({Booking1.Request.Slot})";
    }
}