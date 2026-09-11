using UnityEngine;

public enum GameState { Boot, MainMenu, Playing, GameOver }

[CreateAssetMenu(menuName = "Game/Game State")]
public class GameStateSO : ScriptableObject
{
    public GameState Current { get; private set; }

    public event System.Action<GameState> OnStateChanged;
    
    void OnEnable() => Current = GameState.Boot;

    public void SetState(GameState next)
    {
        if (next == Current) return;
        Current = next;
        OnStateChanged?.Invoke(Current);
    }
}
