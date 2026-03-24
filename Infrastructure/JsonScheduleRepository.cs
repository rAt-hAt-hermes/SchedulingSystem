using System;
using System.IO;
using System.Text.Json;
using SchedulingSystem.Models;

namespace SchedulingSystem.Infrastructure
{
    public class JsonScheduleRepository : IScheduleRepository
    {
        public void Save(Schedule schedule, string path)
        {
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(schedule, options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}", ex);
            }
        }

        public Schedule Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new Schedule { TotalComputers = 20 };
                }

                string json = File.ReadAllText(path);
                var schedule = JsonSerializer.Deserialize<Schedule>(json);
                return schedule ?? new Schedule { TotalComputers = 20 };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки: {ex.Message}", ex);
            }
        }
    }
}