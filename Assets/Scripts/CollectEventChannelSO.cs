using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/Collect Event Channel")]
public class CollectEventChannelSO :  ScriptableObject
{
    public event UnityAction<CollectEvent> OnCollect;
    public void Collected(in CollectEvent e) => OnCollect?.Invoke(e);
}
