using HabitTracker.DadaBaze;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HabitTracker.Helpers
{
    public static class ReminderService
    {
        private static Timer reminderTimer;

        // Запустить напоминания
        public static void Start()
        {
            reminderTimer = new Timer();
            reminderTimer.Interval = 60000; // Проверять каждую минуту
            reminderTimer.Tick += CheckReminders;
            reminderTimer.Start();

            // Сразу проверим при запуске
            CheckReminders(null, null);
        }

        // Остановить напоминания
        public static void Stop()
        {
            if (reminderTimer != null)
            {
                reminderTimer.Stop();
                reminderTimer.Dispose();
                reminderTimer = null;
            }
        }

        // Проверка напоминаний
        private static void CheckReminders(object sender, EventArgs e)
        {
            // Проверяем только если пользователь залогинен
            if (!Session.IsLoggedIn) return;

            // Проверяем время: напоминаем только с 8:00 до 22:00
            int hour = DateTime.Now.Hour;
            if (hour < 8 || hour >= 22) return;

            // Проверяем, все ли привычки отмечены
            var db = new DataBaseHelper();
            int total = db.GetTotalHabitsCount(Session.CurrentUserId);
            int done = db.GetDoneCountToday(Session.CurrentUserId);

            if (total == 0) return;

            // Если не все привычки выполнены — напоминаем
            if (done < total)
            {
                int missed = total - done;
                ShowReminder($"Доброе утро, {Session.CurrentUsername}!\n\n" +
                             $"Вы выполнили {done} из {total} привычек.\n" +
                             $"Осталось: {missed} привычек.\n\n" +
                             "Не забудьте уделить им время!",
                             "Дневник привычек");
            }
            else if (done == total && done > 0)
            {
                // Все привычки выполнены — хвалим!
                ShowReminder($" Отлично, {Session.CurrentUsername}!\n\n" +
                             $"Вы выполнили все {total} привычек!\n" +
                             "Так держать!",
                             "Молодец!");
            }
        }

        // Показать уведомление
        private static void ShowReminder(string message, string title)
        {
            // Показываем только если программа активна
            if (Application.OpenForms.Count > 0)
            {
                // Используем Task для асинхронного показа
                Task.Run(() =>
                {
                    // Небольшая задержка, чтобы не перебивать
                    System.Threading.Thread.Sleep(1000);

                    // Показываем в потоке UI
                    Application.OpenForms[0].Invoke(new Action(() =>
                    {
                        // Используем Toast-уведомление вместо MessageBox
                        var result = MessageBox.Show(message, title,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                });
            }
        }
    }
}
