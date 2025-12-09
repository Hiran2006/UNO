using System;
using System.Collections.Generic;

namespace Uno.Core
{
    public static class UnoRules
    {
        private static Random rng = new Random();

        private static readonly UnoColor[] NormalColors =
        { UnoColor.Red, UnoColor.Yellow, UnoColor.Green, UnoColor.Blue };
        // Fisher–Yates shuffle
        public static void Shuffle<T>(IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }
        public static bool CanPlayCard(UnoCard card, UnoCard topCard, UnoColor currentColor)
        {
            // Wild can always be played
            if (card.Color == UnoColor.Wild)
                return true;

            // Match current color OR rank on top card
            if (card.Color == currentColor)
                return true;

            if (card.Rank == topCard.Rank)
                return true;

            return false;
        }
        // Choose a color for a wild card.
        // For now, pick the color the player has the most of.
        private static UnoColor ChooseColorForWild(GameState state, PlayerState player)
        {
            // Count colors in hand (only normal colors)
            var counts = new Dictionary<UnoColor, int>
    {
        { UnoColor.Red, 0 },
        { UnoColor.Yellow, 0 },
        { UnoColor.Green, 0 },
        { UnoColor.Blue, 0 }
            };

            foreach (var card in player.Hand)
            {
                if (card.Color == UnoColor.Wild) continue;
                if (counts.ContainsKey(card.Color))
                    counts[card.Color]++;
            }

            // Find max count color
            UnoColor bestColor = UnoColor.Red;
            int bestCount = -1;
            foreach (var kv in counts)
            {
                if (kv.Value > bestCount)
                {
                    bestCount = kv.Value;
                    bestColor = kv.Key;
                }
            }

            // If no colored cards, pick random normal color
            if (bestCount <= 0)
            {
                int idx = rng.Next(NormalColors.Length);
                bestColor = NormalColors[idx];
            }

            return bestColor;
        }

        /// <summary>
        /// Create a new GameState:
        /// - shuffle deck
        /// - deal 7 cards each
        /// - flip first card to discard pile
        /// </summary>
        public static GameState CreateNewGame(int playerCount, int cardsPerPlayer = 7)
        {
            if (playerCount < 2)
                throw new ArgumentException("UNO needs at least 2 players");

            var state = new GameState();

            // Create & shuffle deck
            var deckList = UnoDeck.CreateStandardDeck();
            Shuffle(deckList);

            // Fill draw pile (stack: last in is top)
            foreach (var card in deckList)
            {
                state.DrawPile.Push(card);
            }

            // Create players
            for (int i = 0; i < playerCount; i++)
            {
                state.Players.Add(new PlayerState(i));
            }

            // Deal cards
            for (int c = 0; c < cardsPerPlayer; c++)
            {
                for (int p = 0; p < playerCount; p++)
                {
                    DrawOneCard(state, state.Players[p]);
                }
            }

            // Flip first card to discard
            UnoCard first;
            do
            {
                first = state.DrawPile.Pop();
                // (for now we allow any card as first; later we can avoid +4 as first card)
            } while (false);

            state.DiscardPile.Push(first);
            // Set initial CurrentColor
            if (first.Color == UnoColor.Wild)
            {
                // If first card is wild, just pick a random normal color
                int idx = rng.Next(NormalColors.Length);
                state.CurrentColor = NormalColors[idx];
            }
            else
            {
                state.CurrentColor = first.Color;
            }


            state.CurrentPlayerIndex = 0;
            state.Direction = 1;

            return state;
        }

        public static void DrawOneCard(GameState state, PlayerState player)
        {
            if (state.DrawPile.Count == 0)
            {
                // Simple reshuffle: move all but top discard into draw pile
                RefillDrawPileFromDiscard(state);
            }

            if (state.DrawPile.Count > 0)
            {
                var card = state.DrawPile.Pop();
                player.Hand.Add(card);
            }
        }

        private static void RefillDrawPileFromDiscard(GameState state)
        {
            if (state.DiscardPile.Count <= 1) return;

            var top = state.DiscardPile.Pop();
            var temp = new List<UnoCard>();

            while (state.DiscardPile.Count > 0)
            {
                temp.Add(state.DiscardPile.Pop());
            }

            Shuffle(temp);

            foreach (var card in temp)
            {
                state.DrawPile.Push(card);
            }

            state.DiscardPile.Push(top);
        }
        public static List<int> GetPlayableCardIndices(GameState state, PlayerState player)
        {
            var result = new List<int>();
            if (state.DiscardPile.Count == 0) return result;

            var top = state.DiscardPile.Peek();

            for (int i = 0; i < player.Hand.Count; i++)
            {
                if (CanPlayCard(player.Hand[i], top, state.CurrentColor))
                    result.Add(i);
            }

            return result;
        }


        public static void AdvanceToNextPlayer(GameState state)
        {
            int count = state.Players.Count;
            state.CurrentPlayerIndex = (state.CurrentPlayerIndex + state.Direction + count) % count;
        }
        public static void PlayCard(GameState state, PlayerState player, int handIndex)
        {
            var card = player.Hand[handIndex];
            player.Hand.RemoveAt(handIndex);
            state.DiscardPile.Push(card);

            // Update CurrentColor
            if (card.Color == UnoColor.Wild)
            {
                // For now, auto-choose color (later, host/client will choose via UI)
                var chosenColor = ChooseColorForWild(state, player);
                state.CurrentColor = chosenColor;
            }
            else
            {
                state.CurrentColor = card.Color;
            }

            // TODO: later handle action effects: Skip/Reverse/DrawTwo/WildDrawFour

            // Check win condition
            if (player.Hand.Count == 0)
            {
                state.IsFinished = true;
                state.WinnerPlayerIndex = player.PlayerIndex;
            }
        }

    }
}
