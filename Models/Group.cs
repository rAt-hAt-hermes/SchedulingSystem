namespace SchedulingSystem.Models
{
    public sealed class Group
    {
        public string Name { get; }
        public int Priority { get; }

        public Group(string name, int priority)
        {
            Name = name;
            Priority = priority;
        }

        public int GetPriority() => Priority;
    }
}