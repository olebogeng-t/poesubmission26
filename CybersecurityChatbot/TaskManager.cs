using System;
using MySql.Data.MySqlClient;
using System.Text;

namespace CybersecurityChatbot
{
    public class TaskManager
    {
        private string connectionString = "server=localhost;database=CybersecurityDB;uid=root;pwd=olebogengtshetlo81@;";
        private ActivityLog activityLog;

        public TaskManager(ActivityLog log)
        {
            activityLog = log;
        }

        public string AddTask(string title, string description, string reminder)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Tasks (Title, Description, Reminder) VALUES (@title, @desc, @reminder)";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@desc", description);
                    command.Parameters.AddWithValue("@reminder", reminder);
                    command.ExecuteNonQuery();
                }

                activityLog.AddEntry("Task added: " + title + (reminder != "" ? " (Reminder: " + reminder + ")" : " (no reminder set)"));
                return "Task added: '" + title + "'. " + (reminder != "" ? "I'll remind you: " + reminder + "." : "No reminder set.");
            }
            catch (Exception ex)
            {
                return "Error adding task: " + ex.Message;
            }
        }

        public string ViewTasks()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Here are your current tasks:");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Tasks WHERE IsCompleted = FALSE";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();

                    int count = 1;
                    while (reader.Read())
                    {
                        sb.AppendLine(count + ". " + reader["Title"] +
                            " - " + reader["Description"] +
                            (reader["Reminder"].ToString() != "" ? " | Reminder: " + reader["Reminder"] : ""));
                        count++;
                    }

                    if (count == 1)
                        return "You have no pending tasks.";
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Error viewing tasks: " + ex.Message;
            }
        }

        public string CompleteTask(string title)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Tasks SET IsCompleted = TRUE WHERE Title LIKE @title";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@title", "%" + title + "%");
                    command.ExecuteNonQuery();
                }

                activityLog.AddEntry("Task completed: " + title);
                return "Task marked as completed: '" + title + "'.";
            }
            catch (Exception ex)
            {
                return "Error completing task: " + ex.Message;
            }
        }

        public string DeleteTask(string title)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Tasks WHERE Title LIKE @title";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@title", "%" + title + "%");
                    command.ExecuteNonQuery();
                }

                activityLog.AddEntry("Task deleted: " + title);
                return "Task deleted: '" + title + "'.";
            }
            catch (Exception ex)
            {
                return "Error deleting task: " + ex.Message;
            }
        }
    }
}