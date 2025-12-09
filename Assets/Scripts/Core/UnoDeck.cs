using System.Collections.Generic;

namespace Uno.Core
{
    public static class UnoDeck
    {
        public static List<UnoCard> CreateStandardDeck()
        {
            var deck = new List<UnoCard>();

            // Colored cards: 0–9, Skip, Reverse, DrawTwo
            var colors = new[] { UnoColor.Red, UnoColor.Yellow, UnoColor.Green, UnoColor.Blue };

            foreach (var color in colors)
            {
                // One zero
                deck.Add(new UnoCard(color, UnoRank.Zero));

                // Two copies of 1–9, Skip, Reverse, DrawTwo
                UnoRank[] ranks =
                {
                    UnoRank.One, UnoRank.Two, UnoRank.Three, UnoRank.Four, UnoRank.Five,
                    UnoRank.Six, UnoRank.Seven, UnoRank.Eight, UnoRank.Nine,
                    UnoRank.Skip, UnoRank.Reverse, UnoRank.DrawTwo
                };

                foreach (var rank in ranks)
                {
                    deck.Add(new UnoCard(color, rank));
                    deck.Add(new UnoCard(color, rank));
                }
            }

            // Wild cards: 4 Wild, 4 WildDrawFour
            for (int i = 0; i < 4; i++)
            {
                deck.Add(new UnoCard(UnoColor.Wild, UnoRank.Wild));
                deck.Add(new UnoCard(UnoColor.Wild, UnoRank.WildDrawFour));
            }

            return deck;
        }
    }
}
