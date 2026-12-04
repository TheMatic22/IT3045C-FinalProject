
using System.ComponentModel.DataAnnotations;

namespace Api.Models {

    public class Movie {

        [Key]
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Language { get; set; } = string.Empty;
        public int RunTime { get; set; }


    }
}