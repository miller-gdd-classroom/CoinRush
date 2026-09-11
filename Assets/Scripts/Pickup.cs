using Unity.VisualScripting;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] private int scoreAmount;
    [SerializeField] private CollectEventChannelSO collectEventChannel;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerInfo>(out var playerInfo)) return;
        collectEventChannel.Collected(new CollectEvent(playerInfo.Id, scoreAmount));
        Destroy(gameObject);
    }
}
