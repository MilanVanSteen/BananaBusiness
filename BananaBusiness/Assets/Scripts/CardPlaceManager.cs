using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class CardPlaceManager : MonoBehaviour
{
    public static CardPlaceManager Instance { get; private set; }

    [SerializeField] private Camera cam;
    [SerializeField] private float sizeMultiplier = 1.33f; // 0.15 -> 0.2

    private List<Player> players;
    private Player humanPlayer;
    private Card selectedCard;
    private bool cardPlacementActive = false;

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
            if (player.IsCPU) PlaceCPUCards(player);
        
        cardPlacementActive = true;
    }

    private void Update()
    {
        if(cardPlacementActive != true) return;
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

        Card card = hit2D.GetComponentInParent<Card>();
        if (card != null && humanPlayer.HasInHand(card) && !card.IsPlaced)
        {
            SelectCard(card);
            return;
        }

        PlaySlot slot = hit2D.GetComponentInParent<PlaySlot>();
        if (slot != null && selectedCard != null && humanPlayer.PlaySlots.Contains(slot))
            TryPlace(slot, selectedCard);
    }

    private void SelectCard(Card card)
    {
        if(selectedCard == card)
        {
            selectedCard.transform.localScale = selectedCard.transform.localScale * (1 / sizeMultiplier);
            Debug.Log("Deselected card: " + selectedCard.name);
            selectedCard = null;
            return;
        }

        if (selectedCard != null) selectedCard.transform.localScale = card.transform.localScale;

        selectedCard = card;
        card.transform.localScale = card.transform.localScale * sizeMultiplier;
        Debug.Log("Selected card: " + card.name);
    }

    private void TryPlace(PlaySlot slot, Card card)
    {
        if (!slot.PlaceCard(card)) return;

        card.transform.localScale = slot.transform.localScale;
        selectedCard = null;

        Debug.Log("Placed card: " + card.name + " in slot: " + slot.name);

        if (AllPlaced(humanPlayer))
        {
            Debug.Log("Human placed all 4: resolve the turn.");
            cardPlacementActive = false;
            GameManager.Instance.RoundStart();
        }
    }

    private void PlaceCPUCards(Player cpu)
    {
        var cards = cpu.Hand.Where(c => !c.IsPlaced).ToList();
        var empty = cpu.PlaySlots.Where(s => s.IsEmpty).ToList();

        for (int i = 0; i < cards.Count && i < empty.Count; i++)
        {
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
