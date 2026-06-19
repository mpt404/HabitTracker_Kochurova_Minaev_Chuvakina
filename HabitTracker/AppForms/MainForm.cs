using HabitTracker.Helpers;
using HabitTracker.Models;
using HabitTracker.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HabitTracker.AppForms
{
    public partial class MainForm : Form
    {
        private int currentUserId;
        private HabitRepository repository = new HabitRepository();
        private List<Habits> habits = new List<Habits>();

        public MainForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Трекер привычек";
            this.Size = new Size(800, 600);
            LoadHabits();

            SetupReminderTime();
        }

        private void LoadHabits()
        {
            habits = repository.GetHabitsById(currentUserId);
            flowLayoutPanel.Controls.Clear();

            foreach (var habit in habits)
            {
                var card = CreateHabitCard(habit);
                flowLayoutPanel.Controls.Add(card);
            }

            lblCount.Text = $"Всего привычек: {habits.Count}";
            lblWelcome.Text = $"Привет, {Session.CurrentUsername}!";

            UpdateProgress();
        }

        private int GetDoneCountToday()
        {
            return repository.GetDoneCountToday(currentUserId);
        }

        // Получить общее количество привычек
        private int GetTotalHabitsCount()
        {
            return habits.Count;
        }

        // Обновить прогресс-бар
        private void UpdateProgress()
        {
            int total = GetTotalHabitsCount();
            int done = GetDoneCountToday();

            if (total > 0)
            {
                int percent = (done * 100) / total;
                progressBar.Value = Math.Min(percent, 100);
                lblProgress.Text = $"{done} из {total} выполнено ✅";
            }
            else
            {
                progressBar.Value = 0;
                lblProgress.Text = "Нет привычек";
            }
        }

        private Panel CreateHabitCard(Habits habit)
        {
            var panel = new Panel();
            panel.Width = flowLayoutPanel.Width - 40;
            panel.Height = 75; // чуть увеличил высоту, чтобы было просторно
            panel.Margin = new Padding(10, 10, 10, 10);
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;

            // Цветная полоска слева
            var colorStrip = new Panel();
            colorStrip.Width = 8;
            colorStrip.Height = panel.Height;
            colorStrip.BackColor = ColorTranslator.FromHtml(habit.color);
            colorStrip.Dock = DockStyle.Left;

            // ✅ ЧЕКБОКС (сдвинут влево и выровнен по центру)
            var chkDone = new CheckBox();
            chkDone.Size = new Size(22, 22);
            chkDone.Location = new Point(20, 26); // Было 15,28 -> стало 20,26
            chkDone.Checked = repository.IsDoneToday(currentUserId, habit.id_habit);
            chkDone.CheckedChanged += (s, e) =>
            {
                repository.SetDoneToday(currentUserId, habit.id_habit, chkDone.Checked);
                UpdateProgress();
            };

            // ✅ НАЗВАНИЕ (сдвинуто вправо, чтобы не перекрывать галочку)
            var lblName = new Label();
            lblName.Text = habit.habit_name;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.Location = new Point(55, 10); // Было 50,10 -> стало 55,10
            lblName.Size = new Size(350, 25);

            // ✅ ОПИСАНИЕ (тоже сдвинуто)
            var lblDesc = new Label();
            lblDesc.Text = habit.description ?? "";
            lblDesc.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblDesc.ForeColor = Color.Gray;
            lblDesc.Location = new Point(55, 40); // Было 50,40 -> стало 55,40
            lblDesc.Size = new Size(400, 25);

            // Кнопка "Редактировать"
            var btnEdit = new System.Windows.Forms.Button();
            btnEdit.Text = "✏️";
            btnEdit.Size = new Size(40, 35);
            btnEdit.Location = new Point(panel.Width - 100, 20);
            btnEdit.BackColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.FlatAppearance.BorderColor = Color.LightGray;
            btnEdit.Click += (s, e) =>
            {
                using (var editForm = new EditHabitForm(habit, (int)this.currentUserId))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                        this.LoadHabits();
                }
            };

            // Кнопка "Удалить"
            var btnDelete = new System.Windows.Forms.Button();
            btnDelete.Text = "🗑️";
            btnDelete.Size = new Size(40, 35);
            btnDelete.Location = new Point(panel.Width - 50, 20);
            btnDelete.BackColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderColor = Color.LightGray;
            btnDelete.Click += (s, e) =>
            {
                var result = MessageBox.Show($"Удалить привычку \"{habit.habit_name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    repository.DeleteHabit(habit.id_habit, currentUserId);
                    LoadHabits();
                }
            };

            // Добавляем элементы
            panel.Controls.Add(colorStrip);
            panel.Controls.Add(chkDone);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblDesc);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);

            return panel;
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddHAbitForm(currentUserId))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                    LoadHabits();
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (var historyForm = new HistoryForm(currentUserId))
            {
                historyForm.ShowDialog();
            }
        }
        private DateTime reminderTime = DateTime.Today.AddHours(9); // сегодня в 9:00

        private void SetupReminderTime()
        {
            var timePicker = new DateTimePicker();
            timePicker.Format = DateTimePickerFormat.Time;
            timePicker.ShowUpDown = true;
            timePicker.Value = reminderTime;
        }
    }
}
