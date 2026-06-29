using MySql.Data.MySqlClient;
using CyberSecurityAwarenessBot.Models;

namespace CyberSecurityAwarenessBot.Services
{
    /// <summary>
    /// Handles all MySQL database operations for cybersecurity tasks.
    /// Task 1 requirement: integrate a database to store user tasks.
    /// </summary>
    public class DatabaseService
    {
        // Update Uid and Pwd to match your MySQL setup
        private const string ConnectionString =
            "Server=localhost;Database=CyberBotDB;Uid=root;Pwd=ntsoaki05@;";

        /// <summary>
        /// Tests the database connection. Returns true if successful.
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Adds a new task to the database.
        /// </summary>
        public bool AddTask(TaskItem task)
        {
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                string query = "INSERT INTO Tasks (Title, Description, ReminderDate) VALUES (@title, @desc, @reminder)";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@desc", task.Description);
                cmd.Parameters.AddWithValue("@reminder", task.ReminderDate);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Retrieves all tasks from the database.
        /// </summary>
        public List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                string query = "SELECT * FROM Tasks ORDER BY CreatedAt DESC";
                using var cmd = new MySqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(new TaskItem
                    {
                        Id = reader.GetInt32("Id"),
                        Title = reader.GetString("Title"),
                        Description = reader.GetString("Description"),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("ReminderDate"))
                                        ? "" : reader.GetString("ReminderDate"),
                        IsCompleted = reader.GetBoolean("IsCompleted"),
                        CreatedAt = reader.GetDateTime("CreatedAt")
                    });
                }
            }
            catch { /* Return empty list on failure */ }
            return tasks;
        }

        /// <summary>
        /// Marks a task as completed in the database.
        /// </summary>
        public bool MarkTaskCompleted(int taskId)
        {
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                string query = "UPDATE Tasks SET IsCompleted = TRUE WHERE Id = @id";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch { return false; }
        }

        /// <summary>
        /// Deletes a task from the database.
        /// </summary>
        public bool DeleteTask(int taskId)
        {
            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();
                string query = "DELETE FROM Tasks WHERE Id = @id";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch { return false; }
        }
    }
}