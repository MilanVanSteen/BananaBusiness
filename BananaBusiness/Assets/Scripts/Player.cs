using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour, IPlayer
{
    private List<Card> hand;
    public List<Card> Hand
    {
        get { return hand; }
    }

    [SerializeField] private List<PlaySlot> playSlots;
    
    [SerializeField] private bool IsCPU;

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
    }
}
