using SchedulingSystem.Infrastructure;
using SchedulingSystem.Models;

namespace SchedulingSystem.Controllers
{
    public sealed class MainController
    {
        public IScheduleRepository Repository { get; }
        public SchedulerService Scheduler { get; }
        public Schedule CurrentSchedule { get; private set; }

        public MainController()
        {
            Repository = new JsonScheduleRepository();
            CurrentSchedule = new Schedule { TotalComputers = 20 };
            Scheduler = new SchedulerService(CurrentSchedule);
        }

        public void LoadSchedule(string path)
        {
            CurrentSchedule = Repository.Load(path);
        }

        public void SaveSchedule(string path)
        {
            Repository.Save(CurrentSchedule, path);
        }
    }
}