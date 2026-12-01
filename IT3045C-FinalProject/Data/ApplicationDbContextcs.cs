using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            

        }

        
public DbSet<Car> Cars { get; set; }

public DbSet<Games> Games { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Games>().HasData(
            new Games { GameId = 1, Title = "Persona 3 FES", DevName = "Atlus", ReleaseYear = 2007, Genre = "Role Playing Game"},
            new Games { GameId = 1, Title = "Halo: Combat Evolved", DevName = "Bunjie", ReleaseYear = 2001, Genre = "3rd Person Shooter"},
            new Games { GameId = 1, Title = "Five Nights at Freddy's", DevName = "Cawthon", ReleaseYear = 2014, Genre = "Horror"},
            );
        }
    }
}