using UnityEngine;
using Uno.Core;
using System.Collections.Generic;

public class CoreTester : MonoBehaviour
{
    void Start()
    {
        List<UnoCard> deck = UnoDeck.CreateStandardDeck();
        Debug.Log($"UNO deck created. Card count: {deck.Count}");

        // Print first 10 cards as a sanity check
        for (int i = 0; i < 10 && i < deck.Count; i++)
        {
            Debug.Log(deck[i].ToString());
        }
    }
}
