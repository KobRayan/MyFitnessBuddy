using Microsoft.EntityFrameworkCore;


namespace MyFitnessBuddy.Data
{
  
    public class AppDbContext : DbContext
    {
        public DbSet<Aliment> Aliments { get; set; }
        public DbSet<AlimentConsomme> Journal { get; set; }
        public DbSet<Objectifs> ObjectifsUsers { get; set; }


        // This method configures the database connection.
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // We tell EF Core to use a SQLite database file named "carnet.db"
            options.UseSqlite("Data Source=carnet.db");
        }
    }
}