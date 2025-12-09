using UnityEngine;
using Uno.Core;
using System.Collections;
using System.Linq;

public class LocalAutoTester : MonoBehaviour
{
    [SerializeField] private int playerCount = 3;

    private GameState state;

    void Start()
    {
        state = UnoRules.CreateNewGame(playerCount);
        Debug.Log($"New UNO game started with {playerCount} players.");
        Debug.Log($"Top card: {state.DiscardPile.Peek()}, CurrentColor: {state.CurrentColor}");

        // Run the game as a coroutine so we can see step by step
        StartCoroutine(GameLoop());
    }

    private IEnumerator GameLoop()
    {
        int turn = 0;

        while (!state.IsFinished && turn < 500) // limit to avoid infinite loops
        {
            var currentPlayer = state.Players[state.CurrentPlayerIndex];
            Debug.Log($"--- Turn {turn}, Player {currentPlayer.PlayerIndex}'s turn ---");

            var playable = UnoRules.GetPlayableCardIndices(state, currentPlayer);

            if (playable.Count > 0)
            {
                // Pick first playable card (later we’ll use UI instead)
                int chosenIndex = playable[0];
                var chosenCard = currentPlayer.Hand[chosenIndex];

                Debug.Log($"Player {currentPlayer.PlayerIndex} plays {chosenCard}");
                UnoRules.PlayCard(state, currentPlayer, chosenIndex);
                Debug.Log($"Top card now: {state.DiscardPile.Peek()}, CurrentColor: {state.CurrentColor}");

            }
            else
            {
                Debug.Log($"Player {currentPlayer.PlayerIndex} cannot play. Drawing one card.");
                UnoRules.DrawOneCard(state, currentPlayer);
                Debug.Log($"Player {currentPlayer.PlayerIndex} now has {currentPlayer.Hand.Count} cards.");
            }

            if (state.IsFinished)
            {
                Debug.Log($"GAME OVER! Winner: Player {state.WinnerPlayerIndex}");
                yield break;
            }

            UnoRules.AdvanceToNextPlayer(state);

            turn++;
            yield return new WaitForSeconds(.1f);
        }

        if (!state.IsFinished)
        {
            Debug.Log("Game ended due to turn limit (logic bug or infinite loop).");
        }
    }
}
