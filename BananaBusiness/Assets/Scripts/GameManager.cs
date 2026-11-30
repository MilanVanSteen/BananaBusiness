using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = System.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Card Prefabs")]
    [SerializeField] private Card trapPrefab;
    [SerializeField] private Card shufflePrefab;
    [SerializeField] private Card crownPrefab;
    [SerializeField] private Transform cardParent;

    [SerializeField] private int crownAmount = 1;
    [SerializeField] private int trapAmount = 35;
    [SerializeField] private int shuffleAmount = 16;

    private List<Card> deck;
    private List<Player> players;
    public List<Player> Players => players;

    [SerializeField] private float turnTime = 3f; // Time in seconds for CPU to auto-advance turn
    private bool continueTurn;
    public Player CurrentTurnPlayer { get; private set; }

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

    private void Start()
    {
        InitializePlayers();

        GameStart();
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

    private void GameStart()
    {
        // Create and shuffle the deck before the round
        CreateDeck();

        // Draw the initial hand for the round
        List<Card> handCards = DrawCardsInPlay();

        //Cards randomly fill hands, 4 for each player
        FillHands(handCards);

        CardPlaceManager.Instance.BeginPlacement();
    }

    public void RoundStart()
    {
        StartCoroutine(PlayTurns());
    }

    private IEnumerator PlayTurns()
    {
        foreach (Player player in players)
        {
            continueTurn = false;

            CurrentTurnPlayer = player;
            player.StartTurn();

            if (player.IsCPU)
            {
                float endTime = Time.time + turnTime;

                while (!continueTurn && Time.time < endTime)
                    yield return null;
            }
            else
            {
                while (!continueTurn)
                    yield return null;
            }
        }

        CurrentTurnPlayer = null;
        Debug.Log("Round complete.");
    }

    public void NextTurn()
    {
        continueTurn = true;
    }

    private void Update()
    {
        // if (CurrentPlayer != null && CurrentPlayer.IsCPU && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        // {
        //     NextTurn();
        // }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            NextTurn();
        }
    }

    private void CreateDeck()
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

    private List<Card> DrawCardsInPlay()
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

    private void FillHands(List<Card> handCards)
    {
        var random = new Random();

        foreach (Player player in players)
        {
            player.ClearHand();

            for (int i = 0; i < 4 && handCards.Count > 0; i++)
            {
                int index = random.Next(handCards.Count);
                Card card = handCards[index];
                handCards.RemoveAt(index);

                player.AddtoHand(card);
                card.SetVisible(true);
            }
        }
      
        Debug.Log("Hands after filling:");
        foreach (Player player in players)
        {
            Debug.Log(string.Join(", ", player.Hand.Select(card => card.cardType.ToString())));
        }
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
