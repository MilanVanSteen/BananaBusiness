using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = System.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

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
        // Reset game state
        Time.timeScale = 1f; // Ensure time is running
        CurrentTurnPlayer = null;
        
        // Create and shuffle the deck before the round
        CardManager.Instance.CreateDeck();

        // Draw the initial hand for the round
        List<Card> handCards = CardManager.Instance.DrawCardsInPlay();

        // Cards randomly fill hands, 4 for each player
        FillHands(handCards);
        
        CardPlaceManager.Instance.BeginPlacement();
    }

    public void RoundStart()
    {
        UIManager.Instance.ShowStartFirstRoundButton(false);
        
        StartCoroutine(PlayTurns());
    }

    private IEnumerator PlayTurns()
    {
        // Show round UI elements
        UIManager.Instance.ShowRoundItems(true);

        foreach (Player player in players)
        {
            continueTurn = false;

            CurrentTurnPlayer = player;
            player.StartTurn();

            if (player.IsCPU)
            {
                UIManager.Instance.UpdateTurnItems(false); // CPU's turn
                while (!continueTurn)
                    yield return null;
            }
            else
            {
                UIManager.Instance.UpdateTurnItems(true); // player's turn
                while (!continueTurn)
                    yield return null;
            }
        }

        Debug.Log("Round complete.");
        CurrentTurnPlayer = null;

        // Start the next round
        RoundStart();
    }

    public void EndGame()
    {
        Debug.Log("Game ended.");

        // Find who has the crown card - that player wins
        bool playerWon = false;
        Player humanPlayer = players.FirstOrDefault(p => !p.IsCPU);
        
        if (humanPlayer != null)
        {
            // Check if the human player has a crown card in their hand or slots
            bool hasCrown = humanPlayer.Hand.Any(card => card.CardType == CardType.Crown) ||
                            humanPlayer.PlaySlots.Any(slot => !slot.IsEmpty && slot.CardInSlot.CardType == CardType.Crown);
            playerWon = hasCrown;

            if (hasCrown)
            {
                Debug.Log($"Player {humanPlayer.name} has the crown!");
            }
            else
            {
                // Find who has the crown
                Player crownHolder = players.FirstOrDefault(p => 
                    p.Hand.Any(card => card.CardType == CardType.Crown) ||
                    p.PlaySlots.Any(slot => !slot.IsEmpty && slot.CardInSlot.CardType == CardType.Crown));
                
                if (crownHolder != null)
                {
                    Debug.Log($"Player {crownHolder.name} has the crown!");
                }
            }
        }
        
        UIManager.Instance.SetPlayerWon(playerWon);
        UIManager.Instance.ShowEndScreen(true);
    }

    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Clear UI
        UIManager.Instance.ShowEndScreen(false);
        UIManager.Instance.ResumePauseButton(); // Ensure unpaused
        UIManager.Instance.ShowRoundItems(false);
        
        // Clear all cards from play
        ClearAllCards();
        
        // Reset CardManager state
        StopAllCoroutines();
        
        // Start fresh game
        GameStart();
    }

    private void ClearAllCards()
    {
        // Destroy all cards in the scene
        Card[] allCards = FindObjectsByType<Card>();
        foreach (Card card in allCards)
        {
            Destroy(card.gameObject);
        }
        
        // Clear hands and reset lives
        foreach (Player player in players)
        {
            player.ClearHand();
            player.ResetLives();
        }

        // Clear all playslots
        foreach (Player player in players)
        {
            foreach (PlaySlot slot in player.PlaySlots)
            {
                slot.ClearSlot();
            }
        }
    }

    public void NextTurn()
    {
        if (CurrentTurnPlayer != null)
        {
            continueTurn = true;
        }
        else
        {
            Debug.LogWarning("No current turn player set.");
        }
    }

    private void Update()
    {
        if (UIManager.Instance.IsPaused || UIManager.Instance.IsEnded) return; // Block clicks and keys when paused or ended
        if (CurrentTurnPlayer != null && CurrentTurnPlayer.IsCPU && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            NextTurn();
        }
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
                card.transform.localScale = card.transform.localScale * 1.3f;
                card.SetVisible(true);
            }
        }
      
        Debug.Log("Hands after filling:");
        foreach (Player player in players)
        {
            Debug.Log(string.Join(", ", player.Hand.Select(card => card.cardType.ToString())));
        }
    }
}
