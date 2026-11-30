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
    
    private void Update()
    {
        if(GameManager.Instance.CurrentTurnPlayer != this) return;
        if (UIManager.Instance.IsPaused || UIManager.Instance.IsEnded) return; // Block clicks and keys when paused or ended

        if (Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame) CardManager.Instance.DrawACard(this);

        if (Keyboard.current != null && Keyboard.current.sKey.wasPressedThisFrame) CardManager.Instance.StealACard(this);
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
            card.transform.localPosition = new Vector3((hand.Count - 1) * 2f, 0f, 0f);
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
