using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Deck : MonoBehaviour
{
    private int crownAmount = 1;
    private int trapAmount = 35;
    private int shuffleAmount = 16;

    private List<Card> deck;

    private void Start()
    {
        RoundStart();
    }

    private void RoundStart()
    {
        // Create the deck
        CreateDeck();

        Debug.Log("Cards before the shuffle: ");
        deck.ShuffleDeck();
        Debug.Log("Cards after shuffle: ");

        List<Card> handCards = deck.Take(16 - crownAmount).ToList();

        for (int i = 0; i < crownAmount; i++)
        {
            handCards.Add(new(CardType.Crown));
        }
    }

    private void CreateDeck()
    {
        deck = new();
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
