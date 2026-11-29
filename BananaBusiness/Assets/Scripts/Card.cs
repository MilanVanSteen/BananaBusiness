using UnityEngine;

public class Card : MonoBehaviour
{
    [SerializeField] public CardType cardType;
    [SerializeField] private Sprite cardFrontImage;
    [SerializeField] private Sprite cardBackImage;

    public Card(CardType type)
    {
        cardType = type;
    }

    private void Awake()
    {
        if (cardFrontImage == null || cardBackImage == null)
        {
            Debug.LogWarning("Card images are not assigned for " + gameObject.name);
        }
    }
}
