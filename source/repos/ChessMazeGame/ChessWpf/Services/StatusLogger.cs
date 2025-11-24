using System;
using System.Linq;
using ChessWPF.Data;

namespace ChessWpf.Services
{
    public static class StatusLogger
    {
        public static void Log(string message)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            db.StatusLogs.Add(new StatusLog
            {
                Time = DateTime.Now,
                Message = message
            });

            db.SaveChanges();
        }

        public static string[] GetRecent(int count = 10)
        {
            using var db = new AppDbContext();
            return db.StatusLogs
                     .OrderByDescending(x => x.Time)
                     .Take(count)
                     .Select(x => $"{x.Time:HH:mm:ss} - {x.Message}")
                     .ToArray();
        }
    }
}
