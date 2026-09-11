using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameStateSO state;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private ScoreHandler scoreHandler;
    [SerializeField] private List<PlayerController> players;
    [SerializeField] private DisplayHandler displayHandler;

    public static event System.Action OnRestart;

    void OnEnable() => state.OnStateChanged += HandleState;
    void OnDisable() => state.OnStateChanged -= HandleState;
    
    void Start() => state.SetState(GameState.MainMenu);

    void Update()
    {
        if (state.Current == GameState.Playing && gameTimer.TimesUp)
            state.SetState(GameState.GameOver);
    }

    private void ShowResult(GameResult gameResult)
    {
        if (gameResult.Outcome == Outcome.Tie)
            displayHandler.SetResultText($"Both Players TIED {gameResult.Score} - {gameResult.Score}.");
        else
            displayHandler.SetResultText($"Player {gameResult.Winner.Index} WINS!");
    }

    private void SwitchActionMap(string actionMap, float timeScale)
    {
        foreach (var player in players)
        {
            player.SwapActionMaps(actionMap);
        }
        Time.timeScale = timeScale;
    }

    private void HandleState(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.MainMenu:
                OnRestart?.Invoke();
                displayHandler.DisplayUI(true, false);
                SwitchActionMap("UI", 0.0f);
                break;
            
            case GameState.Playing:
                displayHandler.DisplayUI(false, false);
                SwitchActionMap("Player", 1.0f);
                break;
            
            case  GameState.GameOver:
                displayHandler.DisplayUI(false, true);
                SwitchActionMap("UI", 0.0f);
                var result = scoreHandler.GetResult();
                ShowResult(result);
                break;
        }
    }

    public void GoToMainMenu()
    {
        state.SetState(GameState.MainMenu);
    }

    public void StartGame()
    {
        state.SetState(GameState.Playing);
    }
    
}
