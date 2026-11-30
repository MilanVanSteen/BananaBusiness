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
                // float endTime = Time.time + turnTime;

                // while (!continueTurn && Time.time < endTime)
                //     yield return null;

                UIManager.Instance.ShowNextButton(true);
                while (!continueTurn)
                    yield return null;
            }
            else
            {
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

        // Check if player won
        bool playerWon = false;
        Player humanPlayer = players.FirstOrDefault(p => !p.IsCPU);
        if (humanPlayer != null)
        {
            playerWon = humanPlayer.PlaySlots.All(slot => slot.IsEmpty || slot.CardInSlot.CardType == CardType.Crown);
        }
        UIManager.Instance.SetPlayerWon(playerWon);

        UIManager.Instance.ShowEndScreen(true);

        // Implement any additional end game logic here
    }

    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Clear UI
        UIManager.Instance.ShowEndScreen(false);
        UIManager.Instance.ResumePauseButton(); // Ensure unpaused
        UIManager.Instance.ShowNextButton(false);
        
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
            UIManager.Instance.ShowNextButton(false);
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
