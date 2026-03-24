using System;

namespace SchedulingSystem.Models
{
    public sealed class TimeSlot
    {
        public DayOfWeek Day { get; }
        public TimeSpan Start { get; }
        public TimeSpan End { get; }

        public TimeSlot(DayOfWeek day, TimeSpan start, TimeSpan end)
        {
            if (end <= start)
                throw new ArgumentException("Время окончания должно быть позже времени начала");
            Day = day;
            Start = start;
            End = end;
        }

        public bool OverlapsWith(TimeSlot other)
        {
            if (this.Day != other.Day) return false;
            return this.Start < other.End && other.Start < this.End;
        }

        public override string ToString() => $"{Day} {Start:hh\\:mm}-{End:hh\\:mm}";
    }
}