
using System;
using System.Data.SQLite;
using System.Windows.Forms;
using FitnessHealthSystem.Database;
using FitnessHealthSystem.Forms;

namespace FitnessHealthSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            CreateTables();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }

        static void CreateTables()
        {
            using (SQLiteConnection con = DbConnection.GetConnection())
            {
                con.Open();

                string userTable = @"CREATE TABLE IF NOT EXISTS Users(
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Email TEXT,
                                    Password TEXT)";

                string memberTable = @"CREATE TABLE IF NOT EXISTS Members(
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Name TEXT,
                                    Age INTEGER,
                                    Phone TEXT,
                                    Package TEXT,
                                    JoinDate TEXT)";
                string trainerTable = @"CREATE TABLE IF NOT EXISTS Trainers(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT,
    Gender TEXT,
    Specialization TEXT,
    Fee REAL)";

                // FIX: Use 'using' blocks for commands so they close properly!
                using (SQLiteCommand cmd1 = new SQLiteCommand(userTable, con))
                {
                    cmd1.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd2 = new SQLiteCommand(memberTable, con))
                {
                    cmd2.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd3 = new SQLiteCommand(trainerTable, con))
                {
                    cmd3.ExecuteNonQuery();
                }
            } // Connection closes automatically here
        }
    }
}