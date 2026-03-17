using System.ComponentModel.DataAnnotations;

namespace GamerApp.Models
{
    public class Gameplay
    {
        [Key]

        public int GamePlayID { get; set; }

        public int GamerID { get; set; }

        public int GameID { get; set; }

        public TimeSpan Duration {  get; set; }


    }
}
