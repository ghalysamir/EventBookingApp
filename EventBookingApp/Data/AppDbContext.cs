using EventBookingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBookingApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }



        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=GHALY\\SQLEXPRESS;Initial Catalog=EventBookingSystem;Integrated Security=True;Encrypt=False");
            base.OnConfiguring(optionsBuilder);
        }
    }}
