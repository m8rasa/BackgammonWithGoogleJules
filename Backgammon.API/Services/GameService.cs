using Backgammon.API.Models;
using System;
using System.Collections.Concurrent;
using Backgammon.API.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Linq;

namespace Backgammon.API.Services
{
    public class GameService
    {
        private static readonly ConcurrentDictionary<Guid, Game> _games = new ConcurrentDictionary<Guid, Game>();
        private readonly IHubContext<GameHub> _hubContext;

        public GameService(IHubContext<GameHub> hubContext)
        {
            _hubContext = hubContext;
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

            _hubContext.Clients.Group(gameId.ToString()).SendAsync("PlayerJoined", player);

            if (game.Players.Count == 2)
            {
                game.State = GameState.Playing;
                // For now, let's say White always starts. We can add a dice roll for the first turn later.
                game.CurrentPlayer = game.Players.First(p => p.Color == PlayerColor.White);
                _hubContext.Clients.Group(gameId.ToString()).SendAsync("GameStarted", game);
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

            _hubContext.Clients.Group(gameId.ToString()).SendAsync("MoveMade", new { fromPoint, toPoint });
            _hubContext.Clients.Group(gameId.ToString()).SendAsync("GameStateChanged", game);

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
            _hubContext.Clients.Group(gameId.ToString()).SendAsync("DiceRolled", game.Dice);
            return game.Dice;
        }
    }
}
