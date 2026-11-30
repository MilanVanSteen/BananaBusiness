using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    public static CardManager Instance { get; private set; }

    [Header("Card Prefabs")]
    [SerializeField] private Card trapPrefab;
    [SerializeField] private Card shufflePrefab;
    [SerializeField] private Card bananaFakePrefab;
    [SerializeField] private Card crownPrefab;
    [SerializeField] private Transform cardParent;

    [SerializeField] private int crownAmount = 1;
    [SerializeField] private int trapAmount = 10;
    [SerializeField] private int shuffleAmount = 0;
    [SerializeField] private int bananaFakeAmount = 15;

    private List<Card> deck;

    private Card drawnCard;
    public bool HasDrawnCard => drawnCard != null;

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

        for (int i = 0; i < bananaFakeAmount; i++)
        {
            deck.Add(SpawnCard(bananaFakePrefab, CardType.BananaFake));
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

    public void DrawACard(Player activePlayer)
    {
        if (activePlayer == null) return;
        
        if (drawnCard != null)
        {
            Debug.LogWarning("Choose a card to swap before drawing again.");
            return;
        }

        var eligibleSlots = activePlayer.PlaySlots.Where(slot => slot.IsEmpty || (slot.CardInSlot.CardType != CardType.Crown)).ToList();
        if (eligibleSlots.Count == 0)
        {
            Debug.LogWarning("No eligible slots for drawing a card.");
            return;
        }

        drawnCard = DrawFromDeck();
        if (drawnCard == null) return;

        if (activePlayer.IsCPU)
        {
            PlaySlot slot = eligibleSlots[Random.Range(0, eligibleSlots.Count)];
            SwapDrawnCard(activePlayer, slot);
        }
        else
        {
            UIManager.Instance.ShowTurnExplanationGroup(false);
            UIManager.Instance.ShowDrawExplanationGroup(true);

            drawnCard.transform.SetParent(activePlayer.HandArea, false);
            drawnCard.transform.localPosition = Vector3.zero;
            drawnCard.transform.localScale = drawnCard.transform.localScale * CardPlaceManager.Instance.SizeMultiplier;
            drawnCard.SetVisible(true);

            CardPlaceManager.Instance.SetDrawingState();
            Debug.Log("Choose one of your non-crown cards to replace.");
        }
    }

    public void SwapDrawnCard(Player activePlayer, PlaySlot slot)
    {
        if (drawnCard == null || !activePlayer.PlaySlots.Contains(slot) || slot.CardInSlot != null && slot.CardInSlot.CardType == CardType.Crown)
        {
            Debug.LogWarning("That slot cannot be used.");
            return;
        }

        // If the slot is empty, just place the card
        if (slot.IsEmpty)
        {
            drawnCard.transform.localScale = slot.transform.localScale;
            drawnCard.Renderer.sortingLayerName = "CardsInSlots";
            slot.PlaceCard(drawnCard);
            drawnCard.SetVisible(true);

            if (activePlayer.IsCPU)
            {
                drawnCard.ShowCardBack();
            }

            activePlayer.Hand.Add(drawnCard);
            drawnCard = null;
            return;
        }

        // If the slot has a card, swap it
        Card oldCard = slot.CardInSlot;
        int index = activePlayer.Hand.IndexOf(oldCard);
        if (index < 0)
        {
            Debug.LogError("The card in the slot is missing from the player's hand.");
            return;
        }

        drawnCard.transform.SetParent(oldCard.transform.parent, true);
        drawnCard.transform.localScale = oldCard.transform.localScale;
        drawnCard.Renderer.sortingLayerName = oldCard.Renderer.sortingLayerName;

        slot.RemoveCard();
        slot.PlaceCard(drawnCard);
        drawnCard.SetVisible(true);

        // Show card back for CPU players
        if (activePlayer.IsCPU)
        {
            drawnCard.ShowCardBack();
        }

        activePlayer.Hand[index] = drawnCard;
        drawnCard = null;

        Destroy(oldCard.gameObject); // Discard the replaced card.

        UIManager.Instance.ShowMonkeyTextGroup(true);
        UIManager.Instance.UpdateMonkeyText($"{activePlayer.name} drew and placed a card! Cards remaining in deck: " + CountDeck());

        // Check if deck is empty after drawing
        if (CountDeck() == 0)
        {
            Debug.Log("Deck is empty. Ending game...");
            GameManager.Instance.EndGame();
        }

        Debug.Log("Player " + name + " swapped a card.");
    }

    public void StealACard(Player activePlayer)
    {
        if(activePlayer.IsCPU){
            List<Player> targets = GameManager.Instance.Players.Where(player => player != activePlayer && player.PlaySlots.Any(slot => !slot.IsEmpty)).ToList();
            if (targets.Count == 0)
            {
                Debug.LogWarning("No players have cards to steal.");
                return;
            }

            Player target = targets[Random.Range(0, targets.Count)];

            var targetSlots = target.PlaySlots.Where(slot => !slot.IsEmpty).ToList();
            PlaySlot targetSlot = targetSlots[Random.Range(0, targetSlots.Count)];

            var eligibleSlots = activePlayer.PlaySlots.Where(slot => !slot.IsEmpty && slot.CardInSlot.CardType != CardType.Crown).ToList();
            if (eligibleSlots.Count == 0)
            {
                Debug.LogWarning("CPU has no eligible card to swap.");
                return;
            }

            PlaySlot cpuSlot = eligibleSlots[Random.Range(0, eligibleSlots.Count)];

            // Check if the target card is a trap
            Card targetCard = targetSlot.CardInSlot;
            if (targetCard.CardType == CardType.Trap)
            {
                Debug.Log($"Trap found! {activePlayer.name} loses a life!");
                activePlayer.LoseLife();
                
                // Discard the trap
                targetSlot.RemoveCard();
                Destroy(targetCard.gameObject);
                
                // Update UI to show trap event
                UIManager.Instance.ShowMonkeyTextGroup(true);
                UIManager.Instance.UpdateMonkeyText($"{activePlayer.name} tried to steal a card from {target.name} but hit a trap and lost a life! ({activePlayer.Lives} remaining)");
            }
            else
            {
                // Normal swap only if NOT a trap
                SwapTwoCards(activePlayer, targetSlot, cpuSlot, target);
                UIManager.Instance.ShowMonkeyTextGroup(true);
                UIManager.Instance.UpdateMonkeyText($"{activePlayer.name} stole and swapped a card with {target.name}.");
            }
        }
        else
        {
            UIManager.Instance.ShowTurnExplanationGroup(false);
            UIManager.Instance.ShowStealExplanationGroup(true);

            Debug.Log("Human player is attempting to steal a card.");
            CardPlaceManager.Instance.SetStealingState();
        }
    }

    public void SwapTwoCards(Player activePlayer, PlaySlot stealSlot, PlaySlot ownSlot, Player target)
    {
        if (stealSlot == null || ownSlot == null || target == null) return;

        Card stealCard = stealSlot.CardInSlot;
        Card ownCard = ownSlot.CardInSlot;

        if (stealCard == null || ownCard == null) return;

        int targetIndex = target.Hand.IndexOf(stealCard);
        int ownIndex = activePlayer.Hand.IndexOf(ownCard);
        if (ownIndex < 0 || targetIndex < 0)
        {
            Debug.LogError("Own card is missing from player's hand.");
            return;
        }

        Transform stealParent = stealCard.transform.parent;
        Transform ownParent = ownCard.transform.parent;

        stealSlot.RemoveCard();
        ownSlot.RemoveCard();

        stealCard.transform.SetParent(ownParent, true);
        ownCard.transform.SetParent(stealParent, true);

        stealSlot.PlaceCard(ownCard);
        ownSlot.PlaceCard(stealCard);

        activePlayer.Hand[ownIndex] = stealCard;
        target.Hand[targetIndex] = ownCard;

        // Show stolen card front for human, back for CPU
        if (!activePlayer.IsCPU)
        {
            stealCard.ShowCardFront();
        }
        else
        {
            stealCard.ShowCardBack();
        }

        // Hide traded card or show back for CPU
        if (!target.IsCPU)
        {
            ownCard.ShowCardFront();
        }
        else
        {
            ownCard.ShowCardBack();
        }

        Debug.Log("Player " + name + " swapped two cards.");
    }

    public int CountDeck()
    {
        return deck.Count;
    }
}
