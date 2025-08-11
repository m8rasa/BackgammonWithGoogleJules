using Backgammon.API.Models;
using System;
using System.Collections.Concurrent;
using System.Linq;

namespace Backgammon.API.Services
{
    public class GameService
    {
        private static readonly ConcurrentDictionary<Guid, Game> _games = new ConcurrentDictionary<Guid, Game>();

        public GameService()
        {
        }

        public Game CreateGame()
        {
            var game = new Game();
            _games.TryAdd(game.Id, game);
            return game;
        }

        public Game GetGame(Guid gameId)
        {
            _games.TryGetValue(gameId, out var game);
            return game;
        }

        public Player AddPlayer(Guid gameId, string connectionId)
        {
            var game = GetGame(gameId);
            if (game == null || game.Players.Count >= 2)
            {
                return null;
            }

            var playerColor = game.Players.Any() ? PlayerColor.Black : PlayerColor.White;
            var player = new Player { ConnectionId = connectionId, Color = playerColor };
            game.Players.Add(player);

            if (game.Players.Count == 2)
            {
                game.State = GameState.Playing;
                // For now, let's say White always starts. We can add a dice roll for the first turn later.
                game.CurrentPlayer = game.Players.First(p => p.Color == PlayerColor.White);
            }

            return player;
        }

        public bool MakeMove(Guid gameId, PlayerColor playerColor, int fromPoint, int toPoint)
        {
            var game = GetGame(gameId);
            if (game == null || game.State != GameState.Playing || game.CurrentPlayer.Color != playerColor)
            {
                return false;
            }

            // TODO: Implement move validation and execution logic here.
            // For now, we'll just switch the current player.
            game.CurrentPlayer = game.Players.First(p => p.Color != playerColor);

            return true;
        }

        public Dice RollDice(Guid gameId, PlayerColor playerColor)
        {
            var game = GetGame(gameId);
            if (game == null || game.State != GameState.Playing || game.CurrentPlayer.Color != playerColor)
            {
                return null;
            }

            game.Dice.Roll();
            return game.Dice;
        }
    }
}
