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
        public DbSet<Movie> Movie { get; set; }
        public DbSet<Members> Members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    Id = 1,
                    ModelNumber = "Toyota Camry",
                    Color = "Red",
                    Year = 2020,
                    Mileage = 20000,
                    EngineSize = 2.5
                },
                new Car
                {
                    Id = 2,
                    ModelNumber = "Honda Accord",
                    Color = "Blue",
                    Year = 2019,
                    Mileage = 20000,
                    EngineSize = 2.0
                },
                new Car
                {
                    Id = 3,
                    ModelNumber = "Ford Mustang",
                    Color = "Black",
                    Year = 2021,
                    Mileage = 10000,
                    EngineSize = 5.0
                }
            );

            modelBuilder.Entity<Games>().HasData(
                new Games { GameId = 1, Title = "Persona 3 FES", DevName = "Atlus", ReleaseYear = 2007, Genre = "Role Playing Game" },
                new Games { GameId = 2, Title = "Halo: Combat Evolved", DevName = "Bunjie", ReleaseYear = 2001, Genre = "3rd Person Shooter" },
                new Games { GameId = 3, Title = "Five Nights at Freddy's", DevName = "Cawthon", ReleaseYear = 2014, Genre = "Horror" }
            );
        }
    }
}