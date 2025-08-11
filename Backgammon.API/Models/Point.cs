using System.Collections.Generic;

namespace Backgammon.API.Models
{
    public class Point
    {
        public int Number { get; set; }
        public List<Checker> Checkers { get; set; } = new List<Checker>();
    }
}
