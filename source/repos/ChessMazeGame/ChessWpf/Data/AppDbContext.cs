using Microsoft.EntityFrameworkCore;

namespace ChessWPF.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<StatusLog> StatusLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=chess_status.db");
        }
    }
}
