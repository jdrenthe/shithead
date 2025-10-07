using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Shithead.Server.Hubs;
using Shithead.Shared.Models;

namespace Shithead.Server.Tests
{
    [TestClass]
    [DoNotParallelize] 
    public class GameHubTests
    {
        // Setup mock
        private Mock<IHubCallerClients> _mockClients;
        private Mock<IGroupManager> _mockGroups;
        private Mock<IClientProxy> _mockClientProxy;
        private Mock<HubCallerContext> _mockContext;

        private GameHub _gameHub;

        private const string GroupId = "testGroupId";

        private readonly Player player1 = new Player(new User("Player1Name", "img"));
        private readonly Player player2 = new Player(new User("Player2Name", "img"));

        private GameState GameState
        {
            get { return DictionaryMaps.GamesMap[GroupId]; }
        }

        private Player CurrentPlayer
        {
            get { return GameState.Players[GameState.CurrentPlayerIndex]; }
        }

        #region private

        private void VerifyGroupAddCall(Times times)
        {
            _mockGroups.Verify(
                groups => groups.AddToGroupAsync(It.IsAny<string>(), GroupId, default),
                times
            );
        }

        private void VerifyGameStateSendCall(Times times)
        {
            _mockClientProxy.Verify(
                clientProxy => clientProxy.SendCoreAsync(
                    "ReceiveGameState",
                    It.Is<object[]>(o => o.Length == 1 && o[0] is GameState),
                    default
                ),
                times
            );
        }

        #endregion private

        #region public

        [TestInitialize]
        public void TestInitialize()
        {
            _mockClients = new Mock<IHubCallerClients>();
            _mockGroups = new Mock<IGroupManager>();

            _mockClientProxy = new Mock<IClientProxy>();
            _mockClients.Setup(clients => clients.Group(GroupId)).Returns(_mockClientProxy.Object);

            // Mock the Context
            _mockContext = new Mock<HubCallerContext>();
            _mockContext.Setup(context => context.ConnectionId).Returns("TestConnectionId");

            // Initialize the GameHub
            _gameHub = new GameHub
            {
                Clients = _mockClients.Object,
                Groups = _mockGroups.Object,
                Context = _mockContext.Object
            };
        }

        [TestMethod]
        public async Task CreateGroup_ShouldAddPlayerAndGroup()
        {
            // Act
            await _gameHub.GetGameState(player1.Details, GroupId);

            // Assert
            Assert.IsNotNull(GameState);
            Assert.IsTrue(
                GameState.Players.Exists(
                    p => p.Details.Id == player1.Details.Id &&
                    p.Details.Name == player1.Details.Name
                ),
                $"{player1.Details.Name} does not exist in the game state."
            );

            VerifyGroupAddCall(Times.Once());
            VerifyGameStateSendCall(Times.Once());
        }

        [TestMethod]
        public async Task JoinGame_ShouldAddPlayerToExistingGroup()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);

            // Act  
            await _gameHub.JoinGame(GroupId, player2.Details);

            // Assert
            Assert.IsNotNull(GameState);
            Assert.IsTrue(
                GameState.Players.Exists(
                    p => p.Details.Id == player2.Details.Id &&
                    p.Details.Name == player2.Details.Name
                ),
                $"{player2.Details.Name} does not exist in the game state."
            );

            VerifyGroupAddCall(Times.Exactly(2));
            VerifyGameStateSendCall(Times.Exactly(2));
        }

        [TestMethod]
        public async Task StartGame_ShouldDealInitialCards()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);

            int cardAmount = 3;

            // Act
            await _gameHub.StartGame(GroupId);

            // Assert
            Assert.IsNotNull(GameState);
            GameState.Players.ForEach(p =>
            {
                Assert.IsTrue(
                    p.HandCards.Count == cardAmount &&
                    p.FaceUpCards.Count == cardAmount &&
                    p.FaceDownCards.Count == cardAmount,
                    $"{p.Details.Name} width id: {p.Details.Id} should each have {cardAmount} cards in HandCards, FaceUpCards, and FaceDownCards."
                );

                Assert.IsTrue(
                    p.Details.Image == "/img/user-stock.jpeg",
                    $"Images was not removed for {p.Details.Name}. Image: {p.Details.Image}"
                );
            });

            VerifyGameStateSendCall(Times.Exactly(3));
        }

        [TestMethod]
        public async Task SwapCards_ShouldSwapCards()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);
            await _gameHub.StartGame(GroupId);

            int handCardIndex = 0;
            int faceUpCardIndex = 0;

            Assert.IsNotNull(GameState);
            var playerOne = GameState.GetPlayer(player1.Details.Id);

            // Set var old card value for assert
            var oldHandCardValue = playerOne.HandCards[handCardIndex].Value;
            var oldFaceUpCardValue = playerOne.FaceUpCards[faceUpCardIndex].Value;

            // Act
            await _gameHub.SwapCards(GroupId, player1.Details.Id, handCardIndex, faceUpCardIndex);

            // Assert
            playerOne = GameState.GetPlayer(player1.Details.Id);

            // Verify that cards were swapped
            Assert.AreEqual(
                oldFaceUpCardValue,
                playerOne.HandCards[handCardIndex].Value,
                $"Old faced up card value {oldFaceUpCardValue} is not equal to hand card value {playerOne.HandCards[handCardIndex].Value}."
            );

            Assert.AreEqual(
                oldHandCardValue,
                playerOne.FaceUpCards[faceUpCardIndex].Value,
                $"Old hand card value {oldHandCardValue} is not equal to faced up card value {playerOne.FaceUpCards[faceUpCardIndex].Value}."
            );

            VerifyGameStateSendCall(Times.Exactly(4));
        }

        [TestMethod]
        public async Task SetPlayerReady_ShouldMarkPlayerAsReady()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);
            await _gameHub.StartGame(GroupId);

            // Act
            foreach (var player in GameState.Players)
                await _gameHub.SetPlayerReady(GroupId, player.Details.Id);

            // Assert
            GameState.Players.ForEach(p =>
            {
                // Verify that the player's "IsReady" status is updated
                Assert.IsTrue(p.IsReady, $"{p.Details.Name} should be marked as ready width id: {p.Details.Id}.");
            });

            VerifyGameStateSendCall(Times.Exactly(3 + GameState.Players.Count));
        }

        [TestMethod]
        public async Task PlayCard_ShouldUpdateGameState()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);
            await _gameHub.StartGame(GroupId);

            foreach (var player in GameState.Players)
                await _gameHub.SetPlayerReady(GroupId, player.Details.Id);

            var lowestValue = CurrentPlayer.HandCards.Min(card => card.Value);
            var lowestCard = CurrentPlayer.HandCards.First(card => card.Value == lowestValue);

            // Act
            await _gameHub.PlayCards(GroupId, CurrentPlayer.Details.Id, new List<Card> { lowestCard });

            // Assert
            Assert.IsTrue(
                GameState.Pile.Contains(lowestCard),
                $"The pile does not contain a card with value {lowestCard.Value} and suit {lowestCard.Symbol}."
            );

            VerifyGameStateSendCall(Times.Exactly(4 + GameState.Players.Count));
        }

        [TestMethod]
        public async Task DecideHigherOrLower_ShouldUpDateGameState()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);
            await _gameHub.StartGame(GroupId);

            foreach (var player in GameState.Players)
                await _gameHub.SetPlayerReady(GroupId, player.Details.Id);

            var cards = new List<Card> { new Card(7, Suit.Hearts), new Card(7, Suit.Clubs) };
            CurrentPlayer.HandCards.AddRange(cards);

            // Act
            await _gameHub.PlayCards(GroupId, CurrentPlayer.Details.Id, cards);

            // Assert
            Assert.IsTrue(GameState.SevenState == SevenState.Unset, "Seven state needs to be unset when a 7 is played.");

            // Act
            await _gameHub.DecideHigherOrLower(GroupId, CurrentPlayer.Details.Id, SevenState.Lower);

            // Assert
            Assert.IsTrue(GameState.SevenState == SevenState.Lower, "Seven state needs to be lower or higher.");

            VerifyGameStateSendCall(Times.Exactly(5 + GameState.Players.Count));
        }

        [TestMethod]
        public async Task ResignGame_ThereShouldBeAShithead()
        {
            // Arrange
            await _gameHub.GetGameState(player1.Details, GroupId);
            await _gameHub.JoinGame(GroupId, player2.Details);
            await _gameHub.StartGame(GroupId);

            foreach (var player in GameState.Players)
                await _gameHub.SetPlayerReady(GroupId, player.Details.Id);

            // Act 
            await _gameHub.ResignGame(GroupId, player1.Details.Id);

            // Assert
            Assert.IsTrue(GameState.IsGameOver, "Game should be over.");

            VerifyGameStateSendCall(Times.Exactly(4 + GameState.Players.Count));
        }

        #endregion public
    }
}
