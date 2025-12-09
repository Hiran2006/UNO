using System.Collections.Generic;

namespace Uno.Core
{
    public class PlayerState
    {
        public int PlayerIndex;
        public List<UnoCard> Hand = new List<UnoCard>();
        public bool HasCalledUno = false;

        public PlayerState(int index)
        {
            PlayerIndex = index;
        }
    }
    public class GameState
    {
        public List<PlayerState> Players = new List<PlayerState>();
        public int CurrentPlayerIndex = 0;
        public int Direction = 1; // +1 clockwise, -1 counter-clockwise

        public Stack<UnoCard> DrawPile = new Stack<UnoCard>();
        public Stack<UnoCard> DiscardPile = new Stack<UnoCard>();

        // NEW: color currently in effect (important for Wild cards)
        public UnoColor CurrentColor;

        public bool IsFinished = false;
        public int WinnerPlayerIndex = -1;
    }
}
