namespace Backgammon.API.Models
{
    public enum PlayerColor
    {
        White,
        Black
    }

    public class Player
    {
        public string ConnectionId { get; set; }
        public PlayerColor Color { get; set; }
    }
}
