using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace CyberGaurdChatBot
{
    public class TaskManager
    {
        private string connectionString = "Data Source=" + DatabaseHelper.DbPath + ";Version=3;";

        public void AddTask(string title, string description, string reminder)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO Tasks (Title, Description, ReminderDate, IsCompleted) VALUES (@title, @desc, @date, 0)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@desc", description);
                    command.Parameters.AddWithValue("@date", reminder);
                    command.ExecuteNonQuery();
                }
            }
        } 

        public List<string> GetPendingTasks()
        {
            List<string> tasks = new List<string>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT Title FROM Tasks WHERE IsCompleted = 0";
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(reader["Title"].ToString());
                    }
                }
            }
            return tasks;
        } 
    } 
} 