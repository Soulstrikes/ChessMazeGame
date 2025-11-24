using ChessWinForms.Data;
using System;
using System.IO;
using System.Windows.Forms;

namespace ChessWinForms
{
    internal static class Program
    {
        // Global EF Core context (nullable annotation removed with null-forgiving)
        public static AppDbContext Db { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Create database folder
            string dbFolder = Path.Combine(Application.StartupPath, "Database");
            Directory.CreateDirectory(dbFolder);

            // Database file path
            string dbPath = Path.Combine(dbFolder, "app.db");

            // Initialize DbContext
            Db = new AppDbContext(dbPath);

            // Ensure database is created
            Db.Database.EnsureCreated();

            Application.Run(new MainForm());
        }
    }
}
