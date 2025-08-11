using System;

namespace Backgammon.API.Models
{
    public class Dice
    {
        private static readonly Random _random = new Random();
        public int Die1 { get; private set; }
        public int Die2 { get; private set; }

        public void Roll()
        {
            Die1 = _random.Next(1, 7);
            Die2 = _random.Next(1, 7);
        }
    }
}
