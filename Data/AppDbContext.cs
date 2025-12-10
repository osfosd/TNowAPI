using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using TripNowAPI.Models;

namespace TripNowAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ReservationModel> Reservation { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReservationModel>().ToTable("Reservation");
        }

    }
}
