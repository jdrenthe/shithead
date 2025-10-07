using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shithead.Shared.Models;

namespace Shithead.Shared.Tests
{
    [TestClass]
    public class DeckTests
    {
        [TestMethod]
        public void Deck_ShouldHaveCorrectNumberOfCards()
        {
            var deck = new Deck();
            deck.InitializeDeck();

            Assert.AreEqual(52, deck.Count); // 50 regular cards + 2 Jokers + 2 tens
        }

        [TestMethod]
        public void Draw_ShouldReduceDeckCount()
        {
            var deck = new Deck();
            deck.InitializeDeck();

            deck.Draw();

            Assert.AreEqual(51, deck.Count);
        }

        [TestMethod]
        public void Draw_MultipleCards_ShouldReduceDeckCount()
        {
            var deck = new Deck();
            deck.InitializeDeck();

            deck.Draw(2);

            Assert.AreEqual(50, deck.Count);
        }

        [TestMethod]
        public void Shuffle_ShouldRandomizeDeck()
        {
            var deck1 = new Deck();
            deck1.InitializeDeck();

            var deck2 = new Deck();
            deck2.InitializeDeck();

            deck2.Shuffle();

            // Convert deck cards to simple lists to compare their contents
            var deck1Cards = deck1.Cards.Select(c => new { c.Value, c.Suit }).ToList();
            var deck2Cards = deck2.Cards.Select(c => new { c.Value, c.Suit }).ToList();

            CollectionAssert.AreNotEqual(deck1Cards, deck2Cards);
        }
    }
}
