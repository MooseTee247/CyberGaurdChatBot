using System;
using System.Data.SQLite;
using System.IO;

namespace CyberGaurdChatBot
{
    public static class DatabaseHelper
    {
        public static string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CyberGuard.db");

        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
            {
                connection.Open();
                string sql = "CREATE TABLE IF NOT EXISTS Tasks (ID INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Description TEXT, ReminderDate TEXT, IsCompleted INTEGER)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}