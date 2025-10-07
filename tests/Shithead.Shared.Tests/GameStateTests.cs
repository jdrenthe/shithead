using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shithead.Shared.Models;

namespace Shithead.Shared.Tests
{
    [TestClass]
    public class GameStateTests
    {
        #region Player

        [TestMethod]
        public void GameState_DealInitialCardsToPlayers()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);

            // Act
            gameState.DealInitialCards();

            // Assert
            Assert.AreEqual(2, gameState.Players.Count);
            Assert.AreEqual(52 - 18, gameState.Deck.Count); // 18 cards dealt to players (2 players * 9 cards each)
        }

        [TestMethod]
        public void SetPlayerReady_ShouldMarkPlayerAsReady()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);

            // Act
            gameState.SetPlayerReady(gameState.Players[0].Details.Id);

            // Assert
            Assert.IsTrue(gameState.Players[0].IsReady);
        }

        [TestMethod]
        public void DetermineStartingPlayer_ShouldSetCorrectStartingPlayer()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2")),
                new Player(new User("3", "Player3"))
            };

            players[0].HandCards.AddRange([
                new Card(2, Suit.Hearts), 
                new Card(6, Suit.Spades), 
                new Card(10, Suit.Clubs)]);
            players[1].HandCards.AddRange([
                new Card(3, Suit.Diamonds), 
                new Card(5, Suit.Diamonds), 
                new Card(14, Suit.Spades)]);
            players[2].HandCards.AddRange([
                new Card(3, Suit.Hearts), 
                new Card(7, Suit.Clubs), 
                new Card(1, Suit.Spades)]);

            var gameState = new GameState(players);

            // Act
            gameState.SetPlayerReady(gameState.Players[0].Details.Id);
            gameState.SetPlayerReady(gameState.Players[1].Details.Id);
            gameState.SetPlayerReady(gameState.Players[2].Details.Id);

            // Assert
            Assert.AreEqual(2, gameState.CurrentPlayerIndex);
            Assert.AreEqual(false, gameState.IsClockwise);
        }

        #endregion

        #region PlayCard

        [TestMethod]
        public void PlayCard_ShouldAddCardToPile_IfValidMove()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(5, Suit.Hearts) };

            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.Add(new(6, Suit.Hearts));

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(1, gameState.Pile.Count);
            Assert.AreEqual(3, gameState.Players[0].HandCards.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldClearPile_IfCardValueIs10()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            gameState.Pile.Add(new Card(5, Suit.Diamonds));

            var cards = new List<Card> { new(10, Suit.Hearts) };

            gameState.Players[0].HandCards.Add(cards[0]);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
            Assert.AreEqual(3, gameState.Players[0].HandCards.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldFoolPlayer()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(12, Suit.Spades)};

            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.Add(new(5, Suit.Spades));

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count); // Pile should be empty
            Assert.AreEqual(2, gameState.Players[1].HandCards.Count); // Hand should have cards from pile
        }

        [TestMethod]
        public void PlayCard_ShouldAdvanceToNextPlayer()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(5, Suit.Clubs), new(6, Suit.Clubs) };

            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.AddRange([new(5, Suit.Spades), new(6, Suit.Spades)]);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(1, gameState.CurrentPlayerIndex);
        }

        #endregion

        #region FourOfAKind

        [TestMethod]
        public void PlayCard_ShouldClearPile_IfTop4CardsAreSameValue()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> {new(5, Suit.Spades) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(5, Suit.Hearts),
                new(5, Suit.Diamonds),
                new(5, Suit.Clubs)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldClearPile_IfTopCardsWithTransparentAreSameValue()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(5, Suit.Clubs) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(5, Suit.Hearts),
                new(5, Suit.Diamonds),
                new(8, Suit.Clubs),
                new(5, Suit.Spades)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldClearPile_IfTop4CardsAreTransparent()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(8, Suit.Spades) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(8, Suit.Hearts),
                new(8, Suit.Diamonds),
                new(8, Suit.Clubs)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldClearPile_If4SameValueWithTransparentInBetween()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(5, Suit.Spades) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(5, Suit.Hearts),
                new(5, Suit.Diamonds),
                new(8, Suit.Clubs),
                new(8, Suit.Spades),
                new(5, Suit.Clubs)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldClearPile_If4TransparentWithSameValueCards()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(8, Suit.Clubs) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(8, Suit.Hearts),
                new(8, Suit.Diamonds),
                new(0, Suit.Clubs),
                new(8, Suit.Spades),
                new(0, Suit.Hearts)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(0, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldNotClearPile_IfTop4CardsAreNotSameValue()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            gameState.Pile.AddRange(new List<Card>
            {
                new(5, Suit.Hearts),
                new(5, Suit.Diamonds),
                new(5, Suit.Clubs),
                new(2, Suit.Hearts)
            });

            var cards = new List<Card> { new(5, Suit.Spades) };
            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.Add(new(6, Suit.Clubs));

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(5, gameState.Pile.Count);
        }

        #endregion

        #region Seven

        [TestMethod]
        public void PlayCard_ShouldHandleSeven_WithSameColor()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(7, Suit.Diamonds) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(5, Suit.Hearts)
            });
            gameState.Players[0].HandCards.AddRange(cards);

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(2, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldHandleSeven_WithDifferentColors()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            var cards = new List<Card> { new(7, Suit.Clubs) };

            gameState.Pile.AddRange(new List<Card>
            {
                new(7, Suit.Hearts)
            });
            gameState.Players[0].HandCards.AddRange(cards);
            gameState.SevenState = SevenState.Higher;

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(2, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldHandleSeven_Lower()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            gameState.Pile.AddRange(
            [
                new(7, Suit.Hearts),
                new(8, Suit.Clubs)
            ]);

            var cards = new List<Card> { new(5, Suit.Clubs) };

            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.Add(new(12, Suit.Diamonds));

            gameState.SevenState = SevenState.Lower;

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(3, gameState.Pile.Count);
        }

        [TestMethod]
        public void PlayCard_ShouldHandleSeven_Higher()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player(new User("1", "Player1")),
                new Player(new User("2", "Player2"))
            };

            var gameState = new GameState(players);
            gameState.Pile.AddRange(
            [
                new(7, Suit.Hearts),
                new(8, Suit.Clubs)
            ]);

            var cards = new List<Card> { new(9, Suit.Clubs) };

            gameState.Players[0].HandCards.AddRange(cards);
            gameState.Players[1].HandCards.Add(new(12, Suit.Diamonds));

            gameState.SevenState = SevenState.Higher;

            // Act
            gameState.PlayCards(gameState.Players[0], cards);

            // Assert
            Assert.AreEqual(3, gameState.Pile.Count);
        }

        #endregion
    }
}
