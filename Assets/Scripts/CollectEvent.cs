using UnityEngine;

public readonly struct CollectEvent
{
    public readonly PlayerId Player;
    public readonly int Amount;

    public CollectEvent(PlayerId player, int amount)
    {
        this.Player = player;
        this.Amount = amount;
    }
}
