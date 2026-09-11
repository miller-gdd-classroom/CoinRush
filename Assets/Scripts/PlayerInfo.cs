using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    [SerializeField] private int playerIndex;
    
    public PlayerId Id => new(playerIndex);
    public int GetIndex() => playerIndex;
}
