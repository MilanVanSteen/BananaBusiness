using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int crownAmount = 1;
    [SerializeField] private int trapAmount = 35;
    [SerializeField] private int shuffleAmount = 16;

    private List<Card> deck;
    private List<Player> players;

    private void Start()
    {
        InitializePlayers();

        RoundStart();
    }

    private void InitializePlayers()
    {
        Player[] foundPlayers = FindObjectsByType<Player>();
        
        if(players == null)
        {
            players = new List<Player>(
                foundPlayers
            );
        }
        else
        {
            players.Clear();
            players.AddRange(foundPlayers);
        }
    }

    private void RoundStart()
    {
        // Create and shuffle the deck before the round
        CreateDeck();

        // Draw the initial hand for the round
        List<Card> handCards = DrawCardsInPlay();

        //Cards randomly fill hands, 4 for each player
        FillHands(handCards);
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

        // Shuffle the deck before the round starts
        Debug.Log("Deck cards before the shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString()))); 
        deck.ShuffleDeck();
        Debug.Log("Deck cards after shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString())));
    }

    private List<Card> DrawCardsInPlay()
    {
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

        return handCards;
    }

    private void FillHands(List<Card> handCards)
    {
        var random = new Random();
        foreach (Player player in players)
        {
            for (int i = 0; i < 4; i++)
            {
                int index = random.Next(handCards.Count);
                player.AddtoHand(handCards[index]);
                handCards.RemoveAt(index);
            }
        }
      
        Debug.Log("Hands after filling:");
        foreach (Player player in players)
        {
            Debug.Log(string.Join(", ", player.Hand.Select(card => card.cardType.ToString())));
        }
    }
}
