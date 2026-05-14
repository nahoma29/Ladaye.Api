using Ladaye.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Ladaye.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Driver> Drivers { get; set; }

        public DbSet<Ride> Rides { get; set; }
    }
}