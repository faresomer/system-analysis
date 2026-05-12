using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;

namespace WindowsFormsApp1
{
    internal static class DatabaseHelper
    {
        public const string DefaultUsername = "admin";
        public const string DefaultPassword = "1234";
        private const string DefaultCredentials = DefaultUsername + "@" + DefaultPassword;
        private static readonly string DatabasePath = Path.Combine(Application.StartupPath, "app.db");
        private static readonly string ConnectionString = $"Data Source={DatabasePath};Version=3;";
        private static readonly string UserFilePath = Path.Combine(Application.StartupPath, "user.txt");

        public static void EnsureInitialized()
        {
            EnsureDatabase();
            EnsureDefaultUser();
        }

        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        public static DataTable GetAllStudents()
        {
            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand("select subject, class, id, name from std order by id", conn))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var table = new DataTable();
                conn.Open();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable GetStudentById(string id)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand("select subject, class, id, name from std where id = @id", conn))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var table = new DataTable();
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                adapter.Fill(table);
                return table;
            }
        }

        public static void AddStudent(string subject, string studentClass, string id, string name)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand(
                "insert into std (subject, class, id, name) values (@subject, @class, @id, @name)", conn))
            {
                cmd.Parameters.AddWithValue("@subject", subject);
                cmd.Parameters.AddWithValue("@class", studentClass);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static int DeleteStudent(string id)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand("delete from std where id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static bool StudentExists(string id)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand("select count(1) from std where id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void EnsureDefaultUser()
        {
            if (!File.Exists(UserFilePath))
            {
                File.WriteAllText(UserFilePath, DefaultCredentials);
                return;
            }

            string currentValue = File.ReadAllText(UserFilePath).Trim();
            if (string.IsNullOrWhiteSpace(currentValue) || currentValue == "0@0")
            {
                File.WriteAllText(UserFilePath, DefaultCredentials);
            }
        }

        public static string GetUserFilePath()
        {
            return UserFilePath;
        }

        public static bool ValidateLogin(string username, string password)
        {
            string savedUsername = DefaultUsername;
            string savedPassword = DefaultPassword;

            if (File.Exists(UserFilePath))
            {
                string[] parts = File.ReadAllText(UserFilePath)
                    .Trim()
                    .Split('@');

                if (parts.Length == 2 &&
                    !string.IsNullOrWhiteSpace(parts[0]) &&
                    !string.IsNullOrWhiteSpace(parts[1]))
                {
                    savedUsername = parts[0];
                    savedPassword = parts[1];
                }
            }

            return string.Equals(username.Trim(), savedUsername, StringComparison.Ordinal) &&
                   string.Equals(password.Trim(), savedPassword, StringComparison.Ordinal);
        }

        private static void EnsureDatabase()
        {
            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (var conn = CreateConnection())
            using (var cmd = new SQLiteCommand(@"
                create table if not exists std (
                    subject text not null,
                    class text not null,
                    id text not null primary key,
                    name text not null
                );", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
