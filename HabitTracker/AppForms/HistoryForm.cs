using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HabitTracker.Repository;
using HabitTracker.Models;
using HabitTracker.AppForms;

namespace HabitTracker.AppForms
{
    public partial class HistoryForm : Form
    {
        private HabitRepository repository = new HabitRepository();
        private int currentUserId;
        private List<Habits> habits;
        private List<HabitLogs> logs;
        public HistoryForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Size = new Size(700, 550);

            LoadHabits();
        }

        // Загрузить привычки в ComboBox
        private void LoadHabits()
        {
            habits = repository.GetHabitsById(currentUserId);

            cmbHabits.Items.Clear();
            foreach (var habit in habits)
            {
                cmbHabits.Items.Add(habit.habit_name);
            }

            if (cmbHabits.Items.Count > 0)
            {
                cmbHabits.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("У вас пока нет привычек!", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClose.PerformClick();
            }
        }

        // При выборе привычки — обновить данные
        private void cmbHabits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbHabits.SelectedIndex >= 0)
            {
                int habitId = habits[cmbHabits.SelectedIndex].id_habit;
                LoadLogs(habitId);
                UpdateCalendar();
                UpdateStats();
            }
        }

        // Загрузить логи для привычки
        private void LoadLogs(int habitId)
        {
            logs = repository.GetLogsForMonth(currentUserId, habitId,
                monthCalendar.SelectionStart.Year,
                monthCalendar.SelectionStart.Month);
        }

        // Обновить календарь
        private void UpdateCalendar()
        {
            // Очищаем старые выделенные даты
            monthCalendar.BoldedDates = new DateTime[0];

            if (logs == null || logs.Count == 0)
            {
                return;
            }

            var boldedDates = new List<DateTime>();

            foreach (var log in logs)
            {
                if (DateTime.TryParse(log.log_date, out DateTime date))
                {
                    boldedDates.Add(date);
                }
            }

            // Присваиваем массив дат
            monthCalendar.BoldedDates = boldedDates.ToArray();
            monthCalendar.UpdateBoldedDates();
        }


        // Обновить статистику
        private void UpdateStats()
        {
            if (logs == null || logs.Count == 0)
            {
                lblDoneCount.Text = "✅ Выполнено: 0";
                lblMissedCount.Text = "❌ Пропущено: 0";
                lblStreak.Text = "🔥 Серия: 0 дней";
                lblPercent.Text = "📈 Прогресс: 0%";
                return;
            }

            int done = logs.Count(l => l.is_done == 1);
            int total = logs.Count;
            int missed = total - done;
            int percent = total > 0 ? (done * 100) / total : 0;

            // Подсчёт серии (streak)
            int streak = CalculateStreak();

            lblDoneCount.Text = $"✅ Выполнено: {done}";
            lblMissedCount.Text = $"❌ Пропущено: {missed}";
            lblStreak.Text = $"🔥 Серия: {streak} дней";
            lblPercent.Text = $"📈 Прогресс: {percent}%";
        }

        // Подсчёт серии (сколько дней подряд выполнено)
        private int CalculateStreak()
        {
            if (logs == null || logs.Count == 0) return 0;

            var sortedLogs = logs
                .Where(l => l.is_done==1)
                .Select(l => DateTime.Parse(l.log_date))
                .OrderByDescending(d => d)
                .ToList();

            if (sortedLogs.Count == 0) return 0;

            int streak = 1;
            DateTime current = sortedLogs[0];

            for (int i = 1; i < sortedLogs.Count; i++)
            {
                if ((current - sortedLogs[i]).Days == 1)
                {
                    streak++;
                    current = sortedLogs[i];
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        // При смене месяца — обновить данные
        private void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (cmbHabits.SelectedIndex >= 0)
            {
                int habitId = habits[cmbHabits.SelectedIndex].id_habit;
                LoadLogs(habitId);
                UpdateCalendar();
                UpdateStats();
            }
        }

        // При двойном клике по дню — показать информацию
        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime selectedDate = e.Start;
            string dateStr = selectedDate.ToString("yyyy-MM-dd");

            if (logs != null)
            {
                var log = logs.FirstOrDefault(l => l.log_date == dateStr);
                if (log != null)
                {
                    string status = log.is_done == 1 ? "✅ Выполнено" : "❌ Не выполнено";
                    MessageBox.Show($"📅 {selectedDate.ToLongDateString()}\n{status}",
                        "День", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"📅 {selectedDate.ToLongDateString()}\n❌ Нет данных",
                        "День", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
