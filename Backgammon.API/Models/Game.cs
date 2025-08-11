using System;
using System.Collections.Generic;

namespace Backgammon.API.Models
{
    public enum GameState
    {
        WaitingForPlayers,
        Playing,
        Finished
    }

    public class Game
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Board Board { get; set; } = new Board();
        public List<Player> Players { get; set; } = new List<Player>();
        public Player CurrentPlayer { get; set; }
        public Dice Dice { get; set; } = new Dice();
        public GameState State { get; set; } = GameState.WaitingForPlayers;
    }
}
