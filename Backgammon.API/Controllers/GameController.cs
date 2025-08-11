using Backgammon.API.Models;
using Backgammon.API.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Backgammon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly GameService _gameService;

        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }

        [HttpPost]
        public IActionResult CreateGame()
        {
            var game = _gameService.CreateGame();
            return CreatedAtAction(nameof(GetGame), new { gameId = game.Id }, game);
        }

        [HttpGet("{gameId}")]
        public IActionResult GetGame(Guid gameId)
        {
            var game = _gameService.GetGame(gameId);
            if (game == null)
            {
                return NotFound();
            }
            return Ok(game);
        }

        [HttpPost("{gameId}/join")]
        public IActionResult JoinGame(Guid gameId, [FromBody] string connectionId)
        {
            var player = _gameService.AddPlayer(gameId, connectionId);
            if (player == null)
            {
                return BadRequest("Game is full or does not exist.");
            }
            return Ok(player);
        }

        [HttpPost("{gameId}/roll")]
        public IActionResult RollDice(Guid gameId, [FromBody] PlayerColor playerColor)
        {
            var dice = _gameService.RollDice(gameId, playerColor);
            if (dice == null)
            {
                return BadRequest("Invalid game state or not your turn.");
            }
            return Ok(dice);
        }

        [HttpPost("{gameId}/move")]
        public IActionResult MakeMove(Guid gameId, [FromBody] MoveRequest move)
        {
            var success = _gameService.MakeMove(gameId, move.PlayerColor, move.FromPoint, move.ToPoint);
            if (!success)
            {
                return BadRequest("Invalid move.");
            }
            return Ok();
        }
    }

    public class MoveRequest
    {
        public PlayerColor PlayerColor { get; set; }
        public int FromPoint { get; set; }
        public int ToPoint { get; set; }
    }
}
