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
    private GameState currentState = GameState.Inactive;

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

        UIManager.Instance.ShowIntroText(true);
        SetState(GameState.InitialPlacement);
    }

    private void SetState(GameState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        Debug.Log($"CardPlaceManager state: {currentState}");
    }

    public void SetDrawingState() => SetState(GameState.CardDraw);
    public void SetSwappingState() => SetState(GameState.CardSwap);
    public void SetStealingState() => SetState(GameState.CardSteal);
    public void SetInactiveState() => SetState(GameState.Inactive);

    private void Update()
    {
        if (currentState == GameState.Inactive || humanPlayer == null) return;
        if (UIManager.Instance.IsPaused || UIManager.Instance.IsEnded) return; // Block clicks and keys when paused or ended
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
        Collider2D hit2D = Physics2D.OverlapPoint(worldPos);

        if (hit2D == null) return;

        HandleMouseClick(hit2D);
    }

    private void HandleMouseClick(Collider2D hit2D)
    {
        Card card = hit2D.GetComponentInParent<Card>();
        PlaySlot slot = card != null ? card.Slot : hit2D.GetComponentInParent<PlaySlot>();

        switch (currentState)
        {
            case GameState.InitialPlacement:
                HandleInitialPlacementClick(card, slot);
                break;
            case GameState.CardDraw:
                HandleDrawingClick(hit2D);
                break;
            case GameState.CardSwap:
                HandleSwappingClick(slot);
                break;
            case GameState.CardSteal:
                HandleStealingClick(card, slot);
                break;
        }
    }

    private void HandleInitialPlacementClick(Card card, PlaySlot slot)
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
    }

    private void HandleDrawingClick(Collider2D hit2D)
    {
        if (deck != null && hit2D.gameObject == deck)
        {
            Debug.Log("Deck clicked, drawing card...");

            CardManager.Instance.DrawACard(humanPlayer);
            if (CardManager.Instance.HasDrawnCard)
            {
                SetState(GameState.CardSwap);
            }
        }
        else
        {
            Debug.LogWarning("You must click the DECK to draw a card first!");
        }
    }

    private void HandleSwappingClick(PlaySlot slot)
    {        
        if (!CardManager.Instance.HasDrawnCard || GameManager.Instance.CurrentTurnPlayer != humanPlayer || slot == null || !humanPlayer.PlaySlots.Contains(slot) || (slot.CardInSlot != null && slot.CardInSlot.CardType == CardType.Crown))
        {
            Debug.LogWarning("No card has been drawn yet! You must draw a card first by clicking the DECK. Or it is not your turn.");
            return;
        }
        
        CardManager.Instance.SwapDrawnCard(humanPlayer, slot);
        if (!CardManager.Instance.HasDrawnCard)
        {
            SetInactiveState();

            // Show draw event
            UIManager.Instance.ShowMonkeyTextGroup(true);
            UIManager.Instance.UpdateMonkeyText("You drew and placed a card! Cards remaining in deck: " + CardManager.Instance.CountDeck());

            // End game if deck is now empty
            if (CardManager.Instance.CountDeck() == 0)
            {
                Debug.Log("Deck is empty. Ending game...");
                GameManager.Instance.EndGame();
                return;
            }

            UIManager.Instance.ShowDrawExplanationGroup(false);
            UIManager.Instance.ShowNextButton(true);
        }
    }

    private void HandleStealingClick(Card card, PlaySlot slot)
    {
        if (slot != null && !humanPlayer.PlaySlots.Contains(slot) && !slot.IsEmpty)
        {
            SelectCard(slot.CardInSlot);
            return;
        }

        if (slot != null && selectedCard != null && humanPlayer.PlaySlots.Contains(slot))
        {
            if (slot.IsEmpty)
            {
                Debug.LogWarning("Cannot steal with an empty slot! You must have a card to swap.");
                return;
            }

            if (slot.CardInSlot.CardType == CardType.Crown)
            {
                Debug.LogWarning("Cannot swap with a crown card.");
                return;
            }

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
                
                // Verify the slot still has a card (wasn't emptied by trap/steal)
                if (stealSlot.IsEmpty)
                {
                    Debug.LogWarning("Cannot steal from an empty slot!");
                    return;
                }
                
                // Check if the card being stolen is a trap
                Card cardToSteal = stealSlot.CardInSlot;
                if (cardToSteal.CardType == CardType.Trap)
                {
                    Debug.Log($"Trap found! {humanPlayer.name} loses a life!");
                    humanPlayer.LoseLife();
                    
                    // Discard the trap
                    stealSlot.RemoveCard();
                    Destroy(cardToSteal.gameObject);
                    
                    // Update UI to show trap event
                    UIManager.Instance.ShowMonkeyTextGroup(true);
                    UIManager.Instance.UpdateMonkeyText($"You stole a trap and instead lost a life! ({humanPlayer.Lives} remaining)");
                }
                else
                {
                    // Normal swap only happens if NOT a trap
                    CardManager.Instance.SwapTwoCards(humanPlayer, stealSlot, slot, targetPlayerOwner);
                    UIManager.Instance.ShowMonkeyTextGroup(true);
                    UIManager.Instance.UpdateMonkeyText($"You stole and swapped a card with {targetPlayerOwner.name}!");
                    
                    selectedCard.transform.localScale = selectedCard.transform.localScale * (1 / sizeMultiplier);
                    selectedCard.Renderer.sortingOrder = 0;
                    selectedCard = null;
                }
            }

            SetInactiveState();
            UIManager.Instance.ShowStealExplanationGroup(false);
            UIManager.Instance.ShowNextButton(true);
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
            SetInactiveState();
            UIManager.Instance.ShowIntroText(false);
            UIManager.Instance.ShowStartFirstRoundButton(true);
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
    }

    private bool AllPlaced(Player p) => p.PlaySlots.All(s => !s.IsEmpty);
}
