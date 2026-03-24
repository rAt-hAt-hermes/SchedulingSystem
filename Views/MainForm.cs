using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SchedulingSystem.Models;
using SchedulingSystem.Infrastructure;

namespace SchedulingSystem.Views
{
    public partial class MainForm : Form
    {
        private Schedule currentSchedule;
        private IScheduleRepository repository;
        private DataGridView dgvSchedule;
        private Button btnGenerate;
        private Button btnSave;
        private Button btnLoad;
        private Button btnConflicts;

        public MainForm()
        {
            InitializeComponent();
            CreateControls();
            currentSchedule = new Schedule { TotalComputers = 20 };
            repository = new JsonScheduleRepository();
        }

        private void CreateControls()
        {
            this.Text = "Расписание машинного времени";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 650);

            dgvSchedule = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(860, 500),
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            btnGenerate = new Button { Text = "Сгенерировать", Location = new Point(10, 530), Size = new Size(200, 40) };
            btnGenerate.Click += BtnGenerate_Click;

            btnSave = new Button { Text = "Сохранить", Location = new Point(230, 530), Size = new Size(200, 40) };
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button { Text = "Загрузить", Location = new Point(450, 530), Size = new Size(200, 40) };
            btnLoad.Click += BtnLoad_Click;

            btnConflicts = new Button { Text = "Конфликты", Location = new Point(670, 530), Size = new Size(200, 40) };
            btnConflicts.Click += BtnConflicts_Click;

            this.Controls.Add(dgvSchedule);
            this.Controls.Add(btnGenerate);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnConflicts);
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            currentSchedule = new Schedule { TotalComputers = 20 };
            var requests = GetMockRequests();
            var sortedRequests = requests.OrderByDescending(r => r.GetPriority()).ToList();

            int computerNumber = 1;
            var usedSlots = new Dictionary<string, int>();

            foreach (var request in sortedRequests)
            {
                var booking = new Booking(request);
                string slotKey = $"{request.Slot.Day}-{request.Slot.Start.Hours:D2}:{request.Slot.Start.Minutes:D2}";

                if (!usedSlots.ContainsKey(slotKey))
                    usedSlots[slotKey] = 0;

                int computersNeeded = request.GetComputersNeeded();
                if (usedSlots[slotKey] + computersNeeded <= currentSchedule.TotalComputers)
                {
                    for (int i = 0; i < computersNeeded; i++)
                    {
                        if (computerNumber <= currentSchedule.TotalComputers)
                        {
                            var computer = new Computer($"PC-{computerNumber:D2}", $"Компьютер {computerNumber}");
                            booking.AssignedComputers.Add(computer);
                            computerNumber++;
                        }
                    }
                    booking.IsConfirmed = true;
                    usedSlots[slotKey] += computersNeeded;
                }

                currentSchedule.AddBooking(booking);
            }

            RefreshGrid();
            MessageBox.Show($"Расписание сгенерировано!\nВсего заявок: {currentSchedule.Bookings.Count}", "Успех");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                repository.Save(currentSchedule, "Data/schedule.json");
                MessageBox.Show("Расписание сохранено!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                currentSchedule = repository.Load("Data/schedule.json");
                RefreshGrid();
                MessageBox.Show("Расписание загружено!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnConflicts_Click(object sender, EventArgs e)
        {
            var conflicts = currentSchedule.GetConflicts();
            if (conflicts.Count == 0)
            {
                MessageBox.Show("Конфликтов нет!", "Информация");
            }
            else
            {
                string text = $"Найдено конфликтов: {conflicts.Count}\n\n";
                foreach (var c in conflicts)
                    text += $"{c}\n";
                MessageBox.Show(text, "Конфликты");
            }
        }

        private void RefreshGrid()
        {
            dgvSchedule.Rows.Clear();
            dgvSchedule.Columns.Clear();

            dgvSchedule.Columns.Add("Day", "День");
            dgvSchedule.Columns.Add("Time", "Время");
            dgvSchedule.Columns.Add("Group", "Группа");
            dgvSchedule.Columns.Add("Priority", "Приоритет");
            dgvSchedule.Columns.Add("PC", "ПК");
            dgvSchedule.Columns.Add("Status", "Статус");

            foreach (var booking in currentSchedule.Bookings)
            {
                string status = booking.IsConfirmed ? "Подтверждено" : "Ожидание";
                string computers = booking.AssignedComputers.Count > 0
                    ? string.Join(", ", booking.AssignedComputers.Select(c => c.Name))
                    : "-";

                dgvSchedule.Rows.Add(
                    booking.Request.Slot.Day.ToString(),
                    $"{booking.Request.Slot.Start:hh\\:mm}-{booking.Request.Slot.End:hh\\:mm}",
                    booking.Request.Group.Name,
                    booking.Request.GetPriority(),
                    computers,
                    status
                );
            }
        }

        private List<Request> GetMockRequests()
        {
            var group1 = new Group("ИВТ-101", 5);
            var group2 = new Group("ИВТ-102", 3);

            return new List<Request>
            {
                new IndividualRequest(group1, new TimeSlot(DayOfWeek.Monday, new TimeSpan(8,0,0), new TimeSpan(9,30,0)), "Иванов"),
                new IndividualRequest(group2, new TimeSlot(DayOfWeek.Monday, new TimeSpan(8,0,0), new TimeSpan(9,30,0)), "Петров")
            };
        }

        private void InitializeComponent() { }
    }
}