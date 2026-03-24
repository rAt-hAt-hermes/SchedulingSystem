using SchedulingSystem.Controllers;  // ← Добавьте!
using SchedulingSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SchedulingSystem.Controllers;
using SchedulingSystem.Models;

namespace SchedulingSystem.Views
{
    public partial class ConflictForm : Form
    {
        private readonly MainController controller;
        private readonly List<Conflict> conflicts;
        private ListBox lstConflicts;
        private Button btnResolve;
        private Button btnBack;

        public ConflictForm(MainController controller, List<Conflict> conflicts)
        {
            this.controller = controller;
            this.conflicts = conflicts;
            InitializeComponent();
            CreateControls();
            LoadConflicts();
        }

        private void CreateControls()
        {
            this.Text = "Разрешение конфликтов";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(500, 450);

            var lblTitle = new Label { Text = "Конфликтующие заявки:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            lstConflicts = new ListBox { Location = new System.Drawing.Point(20, 50), Size = new System.Drawing.Size(440, 300) };

            btnResolve = new Button { Text = "Разрешить", Location = new System.Drawing.Point(20, 370), Size = new System.Drawing.Size(210, 40) };
            btnResolve.Click += BtnResolve_Click;

            btnBack = new Button { Text = "Назад", Location = new System.Drawing.Point(250, 370), Size = new System.Drawing.Size(210, 40) };
            btnBack.Click += (s, e) => { var main = new MainForm(); main.Show(); this.Close(); };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lstConflicts);
            this.Controls.Add(btnResolve);
            this.Controls.Add(btnBack);
        }

        private void LoadConflicts()
        {
            lstConflicts.Items.Clear();
            foreach (var conflict in conflicts)
            {
                lstConflicts.Items.Add(conflict.ToString());
            }
        }

        private void BtnResolve_Click(object sender, EventArgs e)
        {
            if (lstConflicts.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите конфликт для разрешения", "Внимание");
                return;
            }

            var conflict = conflicts[lstConflicts.SelectedIndex];

            if (conflict.Booking1.Request.GetPriority() >= conflict.Booking2.Request.GetPriority())
            {
                controller.Scheduler.ResolveConflict(conflict.Booking1, conflict.Booking2);
            }
            else
            {
                controller.Scheduler.ResolveConflict(conflict.Booking2, conflict.Booking1);
            }

            MessageBox.Show("Конфликт разрешён!", "Успех");
            LoadConflicts();
        }

        private void InitializeComponent() { }
    }
}