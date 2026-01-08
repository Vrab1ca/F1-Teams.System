using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace F1_Teams.System.Models
{
   
    public class Formula1
    {
        [Key]
        public string Team { get; set; }
        public string Player1 { get; set; }
        public string Player2 { get; set; }
        public int Number { get; set; }
        public string Engine { get; set; }

    }
}
