using HabitTracker.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HabitTracker.Repository
{
    public class HabitRepository
    {
        private string connectionString = "Data Source=localhost;Initial Catalog=habit_tracker;Integrated Security=True;";

        public List<Habits> GetHabitsById(int userId)
        {
            List<Habits> habits = new List<Habits>();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // ✅ Используем параметры (безопасно от SQL-инъекций)
                string sqlHabit = "SELECT id_habit, habit_name, description, color, target_count FROM Habits WHERE user_id = @userId";
                using (var cmd = new SqlCommand(sqlHabit, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Habits habit = new Habits
                            {
                                id_habit = reader.GetInt32(reader.GetOrdinal("id_habit")),
                                habit_name = reader.GetString(reader.GetOrdinal("habit_name")),
                                description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString(reader.GetOrdinal("description")),
                                color = reader.IsDBNull(reader.GetOrdinal("color")) ? "#4CAF50" : reader.GetString(reader.GetOrdinal("color")),
                                target_count = reader.GetInt32(reader.GetOrdinal("target_count"))
                            };
                            habits.Add(habit);
                        }
                    }
                }
            }
            return habits;
        }

        // Метод для добавления привычки
        public void AddHabit(int userId, string name, string description, string color, int targetCount)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Habits (user_id, habit_name, description, color, target_count) 
                               VALUES (@userId, @name, @description, @color, @targetCount)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description ?? "");
                    cmd.Parameters.AddWithValue("@color", color ?? "#4CAF50");
                    cmd.Parameters.AddWithValue("@targetCount", targetCount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Метод для удаления привычки
        public void DeleteHabit(int habitId, int userId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Habits WHERE id_habit = @habitId AND user_id = @userId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@habitId", habitId);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // Метод для обновления привычки
        public void UpdateHabit(int habitId, int userId, string name, string description, string color, int targetCount)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Habits 
                       SET habit_name = @name, 
                           description = @description, 
                           color = @color, 
                           target_count = @targetCount 
                       WHERE id_habit = @habitId AND user_id = @userId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@habitId", habitId);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description ?? "");
                    cmd.Parameters.AddWithValue("@color", color);
                    cmd.Parameters.AddWithValue("@targetCount", targetCount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Проверить, выполнена ли привычка сегодня
        public bool IsDoneToday(int userId, int habitId)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT is_done FROM HabitLogs WHERE user_id = @userId AND habit_id = @habitId AND log_date = @today";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@habitId", habitId);
                    cmd.Parameters.AddWithValue("@today", today);
                    var result = cmd.ExecuteScalar();
                    return result != null && Convert.ToInt32(result) == 1;
                }
            }
        }

        // Отметить выполнение сегодня
        public void SetDoneToday(int userId, int habitId, bool isDone)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            int doneValue = isDone ? 1 : 0;

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Проверяем, есть ли запись за сегодня
                string checkSql = "SELECT COUNT(*) FROM HabitLogs WHERE user_id = @userId AND habit_id = @habitId AND log_date = @today";
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@userId", userId);
                    checkCmd.Parameters.AddWithValue("@habitId", habitId);
                    checkCmd.Parameters.AddWithValue("@today", today);
                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        // Обновляем существующую запись
                        string updateSql = "UPDATE HabitLogs SET is_done = @isDone WHERE user_id = @userId AND habit_id = @habitId AND log_date = @today";
                        using (var updateCmd = new SqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@userId", userId);
                            updateCmd.Parameters.AddWithValue("@habitId", habitId);
                            updateCmd.Parameters.AddWithValue("@today", today);
                            updateCmd.Parameters.AddWithValue("@isDone", doneValue);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Вставляем новую запись
                        string insertSql = "INSERT INTO HabitLogs (user_id, habit_id, log_date, is_done) VALUES (@userId, @habitId, @today, @isDone)";
                        using (var insertCmd = new SqlCommand(insertSql, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@userId", userId);
                            insertCmd.Parameters.AddWithValue("@habitId", habitId);
                            insertCmd.Parameters.AddWithValue("@today", today);
                            insertCmd.Parameters.AddWithValue("@isDone", doneValue);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // Получить количество выполненных привычек сегодня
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

        // Получить логи привычки за месяц
        public List<HabitLogs> GetLogsForMonth(int userId, int habitId, int year, int month)
        {
            var logs = new List<HabitLogs>();
            string startDate = $"{year}-{month:D2}-01";
            string endDate = $"{year}-{month:D2}-31";

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT * FROM HabitLogs 
                       WHERE user_id = @userId AND habit_id = @habitId 
                       AND log_date >= @startDate AND log_date <= @endDate
                       ORDER BY log_date";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@habitId", habitId);
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var log = new HabitLogs();
                            log.id_log = reader.GetInt32(reader.GetOrdinal("id_log"));
                            log.user_id = reader.GetInt32(reader.GetOrdinal("user_id"));
                            log.habit_id = reader.GetInt32(reader.GetOrdinal("habit_id"));
                            log.log_date = reader.GetString(reader.GetOrdinal("log_date"));
                            log.is_done = reader.GetInt32(reader.GetOrdinal("is_done"));
                            logs.Add(log);
                        }
                    }
                }
            }
            return logs;
        }
    }
}
                        
                        
            
      
