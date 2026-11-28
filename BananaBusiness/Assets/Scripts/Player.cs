using UnityEngine;
using System.Collections.Generic;
public class Player : MonoBehaviour
{
    private List<Card> hand;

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
    
    public List<Card> Hand
    {
        get { return hand; }
    }
}
