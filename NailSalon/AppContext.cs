using Microsoft.EntityFrameworkCore;
using System;
using System.IO;


namespace NailSalon
{
    class AppContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Material> Materials { get; set; }

        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }

        public DbSet<Record> Records { get; set; }  


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(
       AppDomain.CurrentDomain.BaseDirectory,
       "..", "..", "..", "Salon.db");

            dbPath = Path.GetFullPath(dbPath);

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}
