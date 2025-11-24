using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace ChessWinForms.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<MoveHistory> MoveHistories { get; set; }
        public DbSet<FileLog> FileLogs { get; set; }
        public DbSet<PiecePlacement> PiecePlacements { get; set; }

        private readonly string _dbPath;

        // Parameterless constructor for EF Core tools (design-time)
        public AppDbContext()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
            Directory.CreateDirectory(folder);
            _dbPath = Path.Combine(folder, "app.db");
        }

        // Runtime constructor with custom path
        public AppDbContext(string dbPath)
        {
            _dbPath = dbPath;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                options.UseSqlite($"Data Source={_dbPath}");
            }
        }
    }

    // Entities
    public class MoveHistory
    {
        public int Id { get; set; }
        public int LevelId { get; set; }
        public int FromRow { get; set; }
        public int FromCol { get; set; }
        public int ToRow { get; set; }
        public int ToCol { get; set; }
        public DateTime Time { get; set; }
    }

    public class FileLog
    {
        public int Id { get; set; }
        public string FileName { get; set; } = "";
        public string Operation { get; set; } = ""; // "Save" or "Load"
        public DateTime Time { get; set; }
    }

    public class PiecePlacement
    {
        public int Id { get; set; }
        public int LevelId { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public string PieceCode { get; set; } = ""; // e.g. "wK", "bR", "E"
        public DateTime Time { get; set; }
    }
}
