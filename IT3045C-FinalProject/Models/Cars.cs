namespace Api.Models
{
    public class Car
    {
        public int Id { get; set; }

        public string ModelNumber { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Mileage { get; set; }

        public double EngineSize { get; set; }
    }
}