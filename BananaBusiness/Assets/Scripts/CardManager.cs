using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public static CardManager Instance { get; private set; }

    [Header("Card Prefabs")]
    [SerializeField] private Card trapPrefab;
    [SerializeField] private Card shufflePrefab;
    [SerializeField] private Card crownPrefab;
    [SerializeField] private Transform cardParent;

    [SerializeField] private int crownAmount = 1;
    [SerializeField] private int trapAmount = 35;
    [SerializeField] private int shuffleAmount = 16;

    private List<Card> deck;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void CreateDeck()
    {
        if (deck == null)
        {
            deck = new List<Card>();
        }
        else
        {
            foreach (var c in deck) if (c != null) Destroy(c.gameObject);
            deck.Clear();
        }

        for (int i = 0; i < trapAmount; i++)
        {
            deck.Add(SpawnCard(trapPrefab, CardType.Trap));
        }

        for (int i = 0; i < shuffleAmount; i++)
        {
            deck.Add(SpawnCard(shufflePrefab, CardType.Shuffle));
        }

        // Shuffle the deck before the round starts
        Debug.Log("Deck cards before the shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString()))); 
        deck.ShuffleDeck();
        Debug.Log("Deck cards after shuffle: " + string.Join(", ", deck.Select(card => card.cardType.ToString())));
    }
    private Card SpawnCard(Card prefab, CardType type)
    {
        Card card = Instantiate(prefab, cardParent);
        card.Init(type);
        card.SetVisible(false); // hidden until dealt to a hand
        return card;
    }

    public List<Card> DrawCardsInPlay()
    {
        // Draw the initial hand for the round
        List<Card> handCards = deck.Take(16 - crownAmount).ToList();
        deck.RemoveRange(0, handCards.Count);

        // Add the crown cards to the hand
        for (int i = 0; i < crownAmount; i++)
        {
            handCards.Add(SpawnCard(crownPrefab, CardType.Crown));
        }

        // Shuffle the hand after adding crown cards
        Debug.Log("Hand cards before shuffling: " + string.Join(", ", handCards.Select(card => card.cardType.ToString())));
        handCards.ShuffleDeck();
        Debug.Log("Hand cards after shuffling: " + string.Join(", ", handCards.Select(card => card.cardType.ToString())));

        return handCards;
    }

    public Card DrawFromDeck()
    {
        if (deck.Count == 0)
        {
            Debug.LogWarning("The deck is empty.");
            return null;
        }

        Card card = deck[0];
        deck.RemoveAt(0);
        return card;
    }
}
