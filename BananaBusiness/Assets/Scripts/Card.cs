using UnityEngine;

public class Card : MonoBehaviour
{
    public readonly CardType cardType;

    public Card(CardType type)
    {
        cardType = type;
    }
}
