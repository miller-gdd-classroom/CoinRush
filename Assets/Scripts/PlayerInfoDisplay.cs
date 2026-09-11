using UnityEngine;
using TMPro;

public class PlayerInfoDisplay : MonoBehaviour
{
    [SerializeField] private PlayerInfo info;
    [SerializeField] private TextMeshProUGUI playerLabel;

    private int _playerIndex;
    private PlayerId _playerId;

    
    void Start()
    {
        CacheReferences();
        SetPlayerName(info.Id);
    }

    private void CacheReferences()
    {
        _playerIndex = info.GetIndex();
    }

    private void SetPlayerName(PlayerId id)
    {
        if (id.Index != _playerIndex) return;
        playerLabel.text = $"P{_playerIndex + 1}";
    }
}
