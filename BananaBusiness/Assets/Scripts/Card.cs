using UnityEngine;

public class Card : MonoBehaviour
{
    private readonly CardType cardType;

    public Card(CardType type)
    {
        cardType = type;
    }
}
