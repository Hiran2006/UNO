namespace Uno.Core
{
    public enum UnoColor
    {
        Red,
        Yellow,
        Green,
        Blue,
        Wild // for Wild and +4
    }

    public enum UnoRank
    {
        // Number cards
        Zero,
        One,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,

        // Action cards
        Skip,
        Reverse,
        DrawTwo,

        // Wilds
        Wild,
        WildDrawFour
    }

    // Card is pure data, no MonoBehaviour
    public struct UnoCard
    {
        public UnoColor Color;
        public UnoRank Rank;

        public UnoCard(UnoColor color, UnoRank rank)
        {
            Color = color;
            Rank = rank;
        }

        public override string ToString()
        {
            return $"{Color} {Rank}";
        }
    }
}
