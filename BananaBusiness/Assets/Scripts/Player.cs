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

    private Card drawnCard;
    public bool HasDrawnCard => drawnCard != null;
    
    private void Update()
    {
        if(GameManager.Instance.CurrentTurnPlayer != this) return;

        if (Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame) DrawACard();

        if (Keyboard.current != null && Keyboard.current.sKey.wasPressedThisFrame) StealACard();
    }

    public void AddtoHand(Card card)
    {
        if (hand == null)
        {
            hand = new List<Card>();
        }
        // else
        // {
        //     hand.Clear();
        // }

        hand.Add(card);

        card.Renderer.sortingLayerName = "CardsInHands"; // Temporary for all including CPU

        if(handArea != null){
            card.transform.SetParent(handArea, false);
            card.transform.localPosition = new Vector3((hand.Count - 1) * 1.2f, 0f, 0f);
            card.transform.localRotation = Quaternion.identity;
            card.Renderer.sortingLayerName = "CardsInHands";
        }
    }

    public void ClearHand()
    {
        if (hand == null) { hand = new List<Card>(); return; }
        hand.Clear();
    }

    public bool HasInHand(Card card) => hand.Contains(card);

    public void StartTurn()
    {
        if (isCPU)
        {
            if (Random.Range(0, 2) == 0)
                DrawACard();
            else
                StealACard();
            
            return;
        }

        Debug.Log("Player " + name + " is starting their turn.");
        // Add logic for starting the player's turn here
    }

    private void DrawACard()
    {
        if (drawnCard != null)
        {
            Debug.LogWarning("Choose a card to swap before drawing again.");
            return;
        }

        var eligibleSlots = PlaySlots.Where(slot => !slot.IsEmpty && slot.CardInSlot.CardType != CardType.Crown).ToList();
        if (eligibleSlots.Count == 0)
        {
            Debug.LogWarning("No eligible cards to swap.");
            return;
        }

        drawnCard = GameManager.Instance.DrawFromDeck();
        if (drawnCard == null) return;

        if (isCPU)
        {
            PlaySlot slot = eligibleSlots[Random.Range(0, eligibleSlots.Count)];
            SwapDrawnCard(slot);
        }
        else
        {
            drawnCard.transform.SetParent(handArea, false);
            drawnCard.transform.localPosition = Vector3.zero;
            drawnCard.transform.localScale = drawnCard.transform.localScale * CardPlaceManager.Instance.SizeMultiplier;
            drawnCard.SetVisible(true);

            CardPlaceManager.Instance.cardPlacementActive = true;
            Debug.Log("Choose one of your non-crown cards to replace.");
        }
    }

    public void SwapDrawnCard(PlaySlot slot)
    {
        if (drawnCard == null || !PlaySlots.Contains(slot) || slot.IsEmpty || slot.CardInSlot.CardType == CardType.Crown)
        {
            Debug.LogWarning("That card cannot be swapped.");
            return;
        }

        Card oldCard = slot.CardInSlot;
        int index = hand.IndexOf(oldCard);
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

        hand[index] = drawnCard;
        drawnCard = null;

        Destroy(oldCard.gameObject); // Discard the replaced card.

        Debug.Log("Player " + name + " swapped a card.");
    }

    private void StealACard()
    {
        if(isCPU){
            List<Player> targets = GameManager.Instance.Players.Where(player => player != this && player.PlaySlots.Any(slot => !slot.IsEmpty)).ToList();

            if (targets.Count == 0)
            {
                Debug.LogWarning("No players have cards to steal.");
                return;
            }

            Player target = targets[Random.Range(0, targets.Count)];

            var targetSlots = target.PlaySlots.Where(slot => !slot.IsEmpty).ToList();
            PlaySlot targetSlot = targetSlots[Random.Range(0, targetSlots.Count)];

            var eligibleSlots = PlaySlots.Where(slot => !slot.IsEmpty && slot.CardInSlot.CardType != CardType.Crown).ToList();
            if (eligibleSlots.Count == 0)
            {
                Debug.LogWarning("CPU has no eligible card to swap.");
                return;
            }

            PlaySlot cpuSlot = eligibleSlots[Random.Range(0, eligibleSlots.Count)];

            SwapTwoCards(targetSlot, cpuSlot, target);

            Debug.Log($"CPU {name} swapped a card with {target.name}.");
        }
        else
        {
            Debug.Log("Human player is attempting to steal a card.");
            CardPlaceManager.Instance.cardPlacementActive = true;
            CardPlaceManager.Instance.cardStealActive = true;
        }
    }

    public void SwapTwoCards(PlaySlot stealSlot, PlaySlot ownSlot, Player target)
    {
        if (stealSlot == null || ownSlot == null || target == null) return;

        Card stealCard = stealSlot.CardInSlot;
        Card ownCard = ownSlot.CardInSlot;

        if (stealCard == null || ownCard == null) return;

        if (stealCard.CardType == CardType.Trap)
        {
            Debug.Log("CPU found a trap. Trap effect is not implemented yet.");
            return;
        }

        int targetIndex = target.hand.IndexOf(stealCard);
        int ownIndex = hand.IndexOf(ownCard);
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

        hand[ownIndex] = stealCard;
        target.hand[targetIndex] = ownCard;

        Debug.Log("Player " + name + " swapped two cards.");
    }
}
