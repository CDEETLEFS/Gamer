using System.ComponentModel.DataAnnotations;
namespace GamerApp.Models
{
    public class Game
    {
        [Key]
        public int GameID { get; set; }

        public required string GameTitle { get; set; }

        public string Genre { get; set; }

        public DateTime ReleaseDate { get; set; }

        public List<Gameplay> Gameplays { get; set;
    }
}
