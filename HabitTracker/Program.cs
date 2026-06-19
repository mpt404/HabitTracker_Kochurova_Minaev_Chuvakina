using HabitTracker.AppForms;
using HabitTracker.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HabitTracker
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Запуск напоминания
            ReminderService.Start();
            Application.Run(new LoginForm());

            ReminderService.Stop();
        }
    }
}
