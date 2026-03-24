using SchedulingSystem.Models;

namespace SchedulingSystem.Infrastructure
{
    public interface IScheduleRepository
    {
        void Save(Schedule schedule, string path);
        Schedule Load(string path);
    }
}