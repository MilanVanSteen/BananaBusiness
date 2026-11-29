using UnityEngine;
using System.Collections.Generic;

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
}
