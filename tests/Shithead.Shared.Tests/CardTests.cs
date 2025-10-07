using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shithead.Shared.Models;

namespace Shithead.Shared.Tests
{
    [TestClass]
    public class CardTests
    {
        [TestMethod]
        public void CanBePlacedOn_AnyCard_IfValueIs2()
        {
            var cardOnPile = new Card { Value = 2 };
            var otherCard = new Card { Value = 5 };

            Assert.IsTrue(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null));
        }

        [TestMethod]
        public void CanBePlacedOn_AnyCard_IfValueIs8()
        {
            var cardOnPile = new Card { Value = 8 };
            var otherCard = new Card { Value = 11 };

            Assert.IsTrue(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null));
        }

        [TestMethod]
        public void CanBePlacedOn_AnyCard_IfJoker()
        {
            var cardOnPile = new Card { Value = 0 };
            var otherCard = new Card { Value = 3 };

            Assert.IsTrue(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null));
        }

        [TestMethod]
        public void CanBePlacedOn_LowerOrEqualCard()
        {
            var cardOnPile = new Card { Value = 5 };
            var otherCard = new Card { Value = 5 };

            Assert.IsTrue(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null));
        }

        [TestMethod]
        public void CannotBePlacedOn_HigherValueCard()
        {
            var cardOnPile = new Card { Value = 5 };
            var otherCard = new Card { Value = 3 };

            Assert.IsFalse(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null));
        }

        [TestMethod]
        public void CanBePlacedOn_CardWithSameValue()
        {
            var cardOnPile = new Card { Value = 10, Suit = Suit.Hearts };
            var otherCard = new Card { Value = 10, Suit = Suit.Spades };

            Assert.IsTrue(cardOnPile.CanBePlacedOn(otherCard, SevenState.Null)); // Card with empty name can be placed on same value
        }

        [TestMethod]
        public void TenCanOnlyBePlacedOn_LowerOrEqualCard()
        {
            var card = new Card { Value = 10 };
            var lowerCard = new Card { Value = 5 };
            var equalCard = new Card { Value = 10 };
            var higherCard = new Card { Value = 11 };

            Assert.IsFalse(card.CanBePlacedOn(lowerCard, SevenState.Null));
            Assert.IsTrue(card.CanBePlacedOn(equalCard, SevenState.Null));
            Assert.IsTrue(card.CanBePlacedOn(higherCard, SevenState.Null));
        }
    }
}
