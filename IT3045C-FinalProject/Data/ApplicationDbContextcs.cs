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

            modelBuilder.Entity<Movie>().HasData(
                new Movie{
                    MovieId = 1,
                    Title = "Interstellar",
                    Genre = "Science Fiction",
                    ReleaseYear = 2014,
                    Language = "English",
                    RunTime = 169
                    },
                new Movie{
                    MovieId = 2,
                    Title = "The Matrix",
                    Genre = "Science Fiction",
                    ReleaseYear = 1999,
                    Language = "English",
                    RunTime = 136
                },
                new Movie{
                    MovieId = 3,
                    Title = "Parasite",
                    Genre = "Thriller",
                    ReleaseYear = 2019,
                    Language = "Korean",
                    RunTime = 132
                },
                new Movie{
                    MovieId = 4,
                    Title = "Inception",
                    Genre = "Science Fiction",
                    ReleaseYear = 2010,
                    Language = "English",
                    RunTime = 148
                },
                new Movie{
                    MovieId = 5,
                    Title = "Fight Club",
                    Genre = "Drama",
                    ReleaseYear = 1999,
                    Language = "English",
                    RunTime = 139
                },
                new Movie{
                    MovieId = 6,
                    Title = "Whiplash",
                    Genre = "Drama",
                    ReleaseYear = 2014,
                    Language = "English",
                    RunTime = 106
                }
            );

            modelBuilder.Entity<Members>().HasData(
                new Members
                {
                    MembersId = 1,
                    FullName = "Trey Sims",
                    DateOfBirth = new DateTime(2007, 5, 31),
                    Program = "Information Technology",
                    Year = "Sophomore"
                },
                new Members
                {
                    MembersId = 2,
                    FullName = "Lekish Podili",
                    DateOfBirth = new DateTime(2008, 2, 13),
                    Program = "Cybersecurity",
                    Year = "Sophomore"
                },
                new Members
                {
                    MembersId = 3,
                    FullName = "Wes Johson",
                    DateOfBirth = new DateTime(2005, 11, 20),           
                    Program = "Information Technology",
                    Year = "Junior"
                },
                new Members
                {
                    MembersId = 4,
                    FullName = "Estevao Carvalho Previatti",
                    DateOfBirth = new DateTime(2006, 3, 22),
                    Program = "Cybersecurity",
                    Year = "Junior"
                }
            );

        }
    }
}