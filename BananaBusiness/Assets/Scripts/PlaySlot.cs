using UnityEngine;

public class PlaySlot : MonoBehaviour
{
    [SerializeField] private Card cardInSlot;

    public Card CardInSlot => cardInSlot;
    public bool IsEmpty => cardInSlot == null;

    public bool CanAccept(Card card) => IsEmpty;

    public bool PlaceCard(Card card)
    {
        if (!CanAccept(card)) return false;

        cardInSlot = card;
        card.Slot = this;
        card.transform.SetPositionAndRotation(transform.position, transform.rotation);
        return true;
    }

    public Card RemoveCard()
    {
        Card card = cardInSlot;
        cardInSlot = null;
        if (card != null) card.Slot = null;
        return card;
    }

    // private void OnMouseDown()
    // {
    //     // if (Input.GetMouseButtonDown(1)) {
    //     //     // Do right-click stuff here
    //     // }

    //     Debug.Log("PlaySlot clicked collider: " + gameObject.name);
    // }
}