using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Deck : MonoBehaviour
{
    private readonly int crownAmount = 1;
    private readonly int trapAmount = 35;
    private readonly int shuffleAmount = 16;

    private List<Card> deck;

    private void Start()
    {
        RoundStart();
    }

    private void RoundStart()
    {
        // Create the deck before the round
        CreateDeck();

        // Log the deck before shuffling
        Debug.Log("Deck cards before the shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString()))); 
        deck.ShuffleDeck();
        Debug.Log("Deck cards after shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString())));

        // Draw the initial hand for the round
        List<Card> handCards = deck.Take(16 - crownAmount).ToList();

        // Add the crown cards to the hand
        for (int i = 0; i < crownAmount; i++)
        {
            handCards.Add(new(CardType.Crown));
        }

        // Shuffle the hand after adding crown cards
        Debug.Log("Hand cards before shuffling: " + string.Join(", ", handCards.Select(card => card.cardType.ToString())));
        handCards.ShuffleDeck();
        Debug.Log("Hand cards after shuffling: " + string.Join(", ", handCards.Select(card => card.cardType.ToString())));
    }

    private void CreateDeck()
    {
        if (deck == null)
        {
            deck = new List<Card>();
        }
        else
        {
            deck.Clear();
        }

        for (int i = 0; i < trapAmount; i++)
        {
            deck.Add(new(CardType.Trap));
        }

        for (int i = 0; i < shuffleAmount; i++)
        {
            deck.Add(new(CardType.Shuffle));
        }
    }
}
