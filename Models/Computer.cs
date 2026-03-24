namespace SchedulingSystem.Models
{
    public sealed class Computer
    {
        public string Id { get; }
        public string Name { get; }

        public Computer(string id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => Name;
    }
}