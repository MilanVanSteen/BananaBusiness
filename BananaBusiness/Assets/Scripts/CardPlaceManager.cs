using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class CardPlaceManager : MonoBehaviour
{
    public static CardPlaceManager Instance { get; private set; }

    [SerializeField] private Camera cam;
    [SerializeField] private float sizeMultiplier = 1.33f; // 0.15 -> 0.2
    public float SizeMultiplier => sizeMultiplier;
    [SerializeField] private GameObject deck;

    private List<Player> players;
    private Player humanPlayer;
    private Card selectedCard;
    private bool beginPlacementActive = false;
    public bool cardPlacementActive = false;
    public bool cardStealActive = false;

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

    public void BeginPlacement()
    {
        players = GameManager.Instance.Players;
        if (cam == null) cam = Camera.main;

        humanPlayer = players.FirstOrDefault(p => !p.IsCPU);

        foreach (Player player in players)
        {
            if (player.IsCPU) PlaceCPUCards(player);
        }
        
        cardPlacementActive = true;
        beginPlacementActive = true;
    }

    private void Update()
    {
        if(!cardPlacementActive) return;
        if (humanPlayer == null) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
        Collider2D hit2D = Physics2D.OverlapPoint(worldPos);

        if (hit2D == null)
        {
            Debug.Log($"No 2D collider at {worldPos}");
            return;
        }

        Debug.Log($"Hit: {hit2D.name}");

        // Check if deck was clicked
        if (deck != null && hit2D.gameObject == deck)
        {
            CardManager.Instance.DrawACard(humanPlayer);
            return;
        }

        Card card = hit2D.GetComponentInParent<Card>();
        PlaySlot slot = card != null ? card.Slot : hit2D.GetComponentInParent<PlaySlot>();

        if(beginPlacementActive)
        {
            if (card != null && humanPlayer.HasInHand(card) && !card.IsPlaced)
            {
                SelectCard(card);
                return;
            }

            if (slot != null && selectedCard != null && humanPlayer.PlaySlots.Contains(slot))
            {
                TryPlace(slot, selectedCard);
            }

            return;
        }

        if(cardStealActive)
        {
            if (slot != null && !humanPlayer.PlaySlots.Contains(slot) && !slot.IsEmpty)
            {
                // Player clicked on an opponent's card to steal
                Debug.Log("Attempting to steal a card from slot: " + slot.name);
                SelectCard(slot.CardInSlot);
                return;
            }

            if (slot != null && selectedCard != null && humanPlayer.PlaySlots.Contains(slot) && !slot.IsEmpty)
            {
                if(slot.CardInSlot.CardType != CardType.Crown)
                {
                    Debug.Log("Attempting to swap with a non-crown card. Can't.");
                }
                
                // Player clicked on their own card to swap with
                Player targetPlayer = GameManager.Instance.Players.FirstOrDefault(p => p.PlaySlots.Contains(slot.GetComponent<PlaySlot>() == slot ? slot : null));
                
                // Find which player owns the slot with the selectedCard
                Player targetPlayerOwner = null;
                foreach (Player player in players)
                {
                    if (player != humanPlayer && player.PlaySlots.Any(s => s.CardInSlot == selectedCard))
                    {
                        targetPlayerOwner = player;
                        break;
                    }
                }

                if (targetPlayerOwner != null)
                {
                    PlaySlot stealSlot = targetPlayerOwner.PlaySlots.First(s => s.CardInSlot == selectedCard);
                    CardManager.Instance.SwapTwoCards(humanPlayer, stealSlot, slot, targetPlayerOwner);
                    
                    selectedCard.transform.localScale = selectedCard.transform.localScale * (1 / sizeMultiplier);
                    selectedCard.Renderer.sortingOrder = 0;
                    selectedCard = null;
                }

                Debug.Log("Card steal swap complete.");
                cardPlacementActive = false;
                cardStealActive = false;
                GameManager.Instance.NextTurn();
            }
            return;
        }

        if (GameManager.Instance.CurrentTurnPlayer != humanPlayer || !humanPlayer.HasDrawnCard) return;
        if (slot != null && humanPlayer.PlaySlots.Contains(slot) && !slot.IsEmpty && slot.CardInSlot.CardType != CardType.Crown)
        {
            CardManager.Instance.SwapDrawnCard(humanPlayer, slot);
            if (!humanPlayer.HasDrawnCard)
            {
                cardPlacementActive = false;
                GameManager.Instance.NextTurn();
            }
        }
    }

    private void SelectCard(Card card)
    {
        if(selectedCard == card)
        {
            selectedCard.transform.localScale = selectedCard.transform.localScale * (1 / sizeMultiplier);
            selectedCard.Renderer.sortingOrder = 0;
            Debug.Log("Deselected card: " + selectedCard.name);
            selectedCard = null;
            return;
        }

        if (selectedCard != null)
        {
            selectedCard.transform.localScale = card.transform.localScale;
            selectedCard.Renderer.sortingOrder = 0;
        }

        selectedCard = card;
        card.transform.localScale = card.transform.localScale * sizeMultiplier;
        selectedCard.Renderer.sortingOrder = 1;
        Debug.Log("Selected card: " + card.name);
    }

    private void TryPlace(PlaySlot slot, Card card)
    {
        if (!slot.PlaceCard(card)) return;

        card.transform.localScale = slot.transform.localScale;
        selectedCard.Renderer.sortingOrder = 0;
        selectedCard = null;

        Debug.Log("Placed card: " + card.name + " in slot: " + slot.name);

        if (AllPlaced(humanPlayer))
        {
            Debug.Log("Human placed all 4: resolve the turn.");
            cardPlacementActive = false;
            beginPlacementActive = false;
            GameManager.Instance.RoundStart();
        }
    }

    private void PlaceCPUCards(Player cpu)
    {
        var cards = cpu.Hand.Where(c => !c.IsPlaced).ToList();
        var empty = cpu.PlaySlots.Where(s => s.IsEmpty).ToList();

        for (int i = 0; i < cards.Count && i < empty.Count; i++)
        {
            cards[i].transform.localScale = empty[i].transform.localScale;
            empty[i].PlaceCard(cards[i]);
        }
        Debug.Log($"CPU {cpu.name} placed {Mathf.Min(cards.Count, empty.Count)} cards.");
        
        // // Old system for CPU players, automatically place cards in empty play slots
        // for (int i = 0; i < cpu.PlaySlots.Count && i < cpu.Hand.Count; i++)
        // {
        //     if (cpu.PlaySlots[i].IsEmpty)
        //     {
        //         cpu.PlaySlots[i].PlaceCard(cpu.Hand[i]);
        //     }
        // }
        // Debug.Log("CPU placed all cards.");
    }

    private bool AllPlaced(Player p) => p.PlaySlots.All(s => !s.IsEmpty);
}
