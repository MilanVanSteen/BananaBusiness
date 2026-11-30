using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IPlayer
{
    private List<Card> hand;
    public List<Card> Hand => hand;

    [SerializeField] private List<PlaySlot> playSlots;
    public List<PlaySlot> PlaySlots => playSlots;

    [SerializeField] private Transform handArea;
    public Transform HandArea => handArea;
    
    [SerializeField] private bool isCPU;
    public bool IsCPU => isCPU;

    [SerializeField] private int startingLives = 3;
    private int lives;
    public int Lives => lives;
    public bool IsAlive => lives > 0;
    
    private void Awake()
    {
        lives = startingLives;
    }
    private void Update()
    {
        if(GameManager.Instance.CurrentTurnPlayer != this) return;
        if (UIManager.Instance.IsPaused || UIManager.Instance.IsEnded) return; // Block clicks and keys when paused or ended

        if (Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame)
        {
            CardManager.Instance.DrawACard(this);
            if (CardManager.Instance.HasDrawnCard)
            {
                CardPlaceManager.Instance.SetSwappingState();
            }
        }

        if (Keyboard.current != null && Keyboard.current.sKey.wasPressedThisFrame) CardManager.Instance.StealACard(this);
    }

    public void AddtoHand(Card card)
    {
        if (hand == null)
        {
            hand = new List<Card>();
        }

        hand.Add(card);

        card.Renderer.sortingLayerName = "CardsInHands";

        if(handArea != null){
            card.transform.SetParent(handArea, false);
            card.transform.localPosition = new Vector3((hand.Count - 1) * 2f, 0f, 0f);
            card.transform.localRotation = Quaternion.identity;
            card.Renderer.sortingLayerName = "CardsInHands";
            
            // Show card back for CPU, card front for human player
            if (isCPU)
            {
                card.ShowCardBack();
            }
            else
            {
                card.ShowCardFront();
            }
        }
    }

    public void ClearHand()
    {
        if (hand == null) { hand = new List<Card>(); return; }
        hand.Clear();
    }

    public bool HasInHand(Card card) => hand.Contains(card);

    public void LoseLife()
    {
        lives--;
        Debug.Log($"Player {name} lost a life! Lives remaining: {lives}");
        
        if (lives <= 0)
        {
            Debug.Log($"Player {name} is out of the game!");
        }
    }

    public void ResetLives()
    {
        lives = startingLives;
    }

    public void StartTurn()
    {
        if (isCPU)
        {
            if (Random.Range(0, 2) == 0)
                CardManager.Instance.DrawACard(this);
            else
                CardManager.Instance.StealACard(this);
            
            return;
        }

        CardPlaceManager.Instance.SetDrawingState();

        Debug.Log("Player " + name + " is starting their turn.");
        // Add logic for starting the player's turn here
    }
}
