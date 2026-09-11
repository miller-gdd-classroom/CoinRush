using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private PlayerInfo info;
    
    private int _playerIndex;
    private TextMeshProUGUI _scoreText;

    void OnEnable() => ScoreHandler.Collected += OnScoreChanged;
    void OnDisable() => ScoreHandler.Collected -= OnScoreChanged;
    void Start() => CacheReferences();

    private void OnScoreChanged(PlayerId id, int newScore)
    {
        if (id.Index != _playerIndex) return;
        _scoreText.text = $"P{_playerIndex + 1}: {newScore}";
    }

    private void CacheReferences()
    {
        _playerIndex = info.GetIndex(); 
        _scoreText = GetComponent<TextMeshProUGUI>(); 
    }

}
