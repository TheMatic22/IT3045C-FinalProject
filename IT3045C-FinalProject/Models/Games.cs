using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Games
    {
        [Key]
        public int GameId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DevName { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = string.Empty;

        public Games()
        {
        }

        public Games(int gameid, string title, string devname, int releaseyear, string genre)
        {
            GameId = gameid;
            Title = title;
            DevName = devname;
            ReleaseYear = releaseyear;
            Genre = genre;

        }


    }
}
