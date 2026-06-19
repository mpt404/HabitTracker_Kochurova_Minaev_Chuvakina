using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using HabitTracker;
using System.Data.SqlClient;

namespace HabitTracker.DadaBaze
{
    public class DataBaseHelper
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=habit_tracker;Integrated Security=True;";

        // Проверка существует ли пользователь
        public bool UserExists(string username)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM dbo.Users WHERE username = @username";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UserExists ошибка: " + ex.Message);
                return false;
            }
        }

        // Регистрация
        public bool RegisterUser(string username, string password)
        {
            try
            {
                username = username?.Trim() ?? "";
                password = password?.Trim() ?? "";
                if (UserExists(username)) return false;

                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Users (username, pass) VALUES (@username, @pass)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@pass", password);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RegisterUser ошибка: " + ex.Message);
                return false;
            }
        }

        // Вход(возвращает id_user или 0)
        public int LoginUser(string username, string password)
        {
            try
            {
                //username = username?.Trim() ?? "";
                //password = password?.Trim() ?? "";

                using (var conn = new SqlConnection(connectionString))

                {
                    conn.Open();
                    string sql = $"SELECT id_user FROM Users WHERE LTRIM(RTRIM(username)) = @username AND LTRIM(RTRIM(pass)) = @pass";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        var result = cmd.ExecuteScalar();

                        // Если результат null, возвращаем 0
                        return result != null ? Convert.ToInt32(result) : 0;

                    }

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoginUser ошибка: " + ex.Message);
                return 0; // не найден или ошибка
            }
        }

        public int GetDoneCountToday(int userId)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM HabitLogs WHERE user_id = @userId AND log_date = @today AND is_done = 1";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@today", today);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        public int GetTotalHabitsCount(int userId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Habits WHERE user_id = @userId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}