using System.ComponentModel.DataAnnotations;
namespace GamerApp.Models
{
    public class Gamer
    {
        [Key]
        public int GamerID { get; set; }

        public int GameID { get; set; }

        public int GamePlayID { get; set; }


    }
}
