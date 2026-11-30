using UnityEngine;

public class Card : MonoBehaviour
{
    [SerializeField] public CardType cardType;
    public CardType CardType => cardType;

    [SerializeField] private Sprite cardFrontImage;
    [SerializeField] private Sprite cardBackImage;
    [SerializeField] private SpriteRenderer renderer;
    public SpriteRenderer Renderer => renderer;

    public PlaySlot Slot { get; set; }
    public bool IsPlaced => Slot != null;

    public void Init(CardType type)
    {
        cardType = type;
        if (renderer != null) renderer.sprite = cardFrontImage;
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    public void ShowCardFront()
    {
        if (renderer != null) renderer.sprite = cardFrontImage;
    }

    public void ShowCardBack()
    {
        if (renderer != null) renderer.sprite = cardBackImage;
    }
}
