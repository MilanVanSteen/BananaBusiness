using UnityEngine;

public class PlaySlot : MonoBehaviour
{
    [SerializeField] private Card cardInSlot;
    public bool IsEmpty => cardInSlot == null;
}