using Backgammon.API.Hubs;
using Backgammon.API.Models;
using Backgammon.API.Services;
using Microsoft.AspNetCore.SignalR;
using Moq;
using System;
using Xunit;

namespace Backgammon.API.Tests
{
    public class GameServiceTests
    {
        private readonly Mock<IHubContext<GameHub>> _hubContextMock;
        private readonly GameService _gameService;

        public GameServiceTests()
        {
            _hubContextMock = new Mock<IHubContext<GameHub>>();
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            mockClients.Setup(clients => clients.Group(It.IsAny<string>())).Returns(mockClientProxy.Object);
            _hubContextMock.Setup(x => x.Clients).Returns(mockClients.Object);
            _gameService = new GameService(_hubContextMock.Object);
        }

        [Fact]
        public void CreateGame_ShouldReturnNewGame()
        {
            // Act
            var game = _gameService.CreateGame();

            // Assert
            Assert.NotNull(game);
            Assert.Equal(GameState.WaitingForPlayers, game.State);
            Assert.Empty(game.Players);
        }

        [Fact]
        public void AddPlayer_ShouldAddPlayerToGame()
        {
            // Arrange
            var game = _gameService.CreateGame();

            // Act
            var player = _gameService.AddPlayer(game.Id, "conn1");

            // Assert
            Assert.NotNull(player);
            Assert.Single(game.Players);
            Assert.Equal(PlayerColor.White, player.Color);
            Assert.Equal("conn1", player.ConnectionId);
        }

        [Fact]
        public void AddPlayer_SecondPlayer_ShouldStartGame()
        {
            // Arrange
            var game = _gameService.CreateGame();
            _gameService.AddPlayer(game.Id, "conn1");

            // Act
            var player2 = _gameService.AddPlayer(game.Id, "conn2");

            // Assert
            Assert.NotNull(player2);
            Assert.Equal(2, game.Players.Count);
            Assert.Equal(PlayerColor.Black, player2.Color);
            Assert.Equal(GameState.Playing, game.State);
            Assert.NotNull(game.CurrentPlayer);
            Assert.Equal(PlayerColor.White, game.CurrentPlayer.Color);
        }

        [Fact]
        public void AddPlayer_GameFull_ShouldNotAddPlayer()
        {
            // Arrange
            var game = _gameService.CreateGame();
            _gameService.AddPlayer(game.Id, "conn1");
            _gameService.AddPlayer(game.Id, "conn2");

            // Act
            var player3 = _gameService.AddPlayer(game.Id, "conn3");

            // Assert
            Assert.Null(player3);
            Assert.Equal(2, game.Players.Count);
        }

        [Fact]
        public void RollDice_ShouldReturnDice()
        {
            // Arrange
            var game = _gameService.CreateGame();
            _gameService.AddPlayer(game.Id, "conn1");
            _gameService.AddPlayer(game.Id, "conn2");

            // Act
            var dice = _gameService.RollDice(game.Id, PlayerColor.White);

            // Assert
            Assert.NotNull(dice);
            Assert.InRange(dice.Die1, 1, 6);
            Assert.InRange(dice.Die2, 1, 6);
        }

        [Fact]
        public void MakeMove_ShouldSwitchPlayer()
        {
            // Arrange
            var game = _gameService.CreateGame();
            _gameService.AddPlayer(game.Id, "conn1");
            _gameService.AddPlayer(game.Id, "conn2");

            // Act
            var success = _gameService.MakeMove(game.Id, PlayerColor.White, 1, 2);

            // Assert
            Assert.True(success);
            Assert.Equal(PlayerColor.Black, game.CurrentPlayer.Color);
        }
    }
}
