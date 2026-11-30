public interface IPlayer
{
    public void AddtoHand(Card card);

    public void ClearHand();

    public bool HasInHand(Card card);

    public void StartTurn();

    public void SwapDrawnCard(PlaySlot slot);
}
