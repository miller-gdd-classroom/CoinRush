using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float gameDuration = 10.0f;

    private float _timer;
    private float _chimeTime;
    private bool _chime;

    public static event System.Action OnChimed;
    
    public bool TimesUp { get; private set; }

    void OnEnable() => GameManager.OnRestart += ResetTimer;
    void OnDisable() => GameManager.OnRestart -= ResetTimer;
    void Start() => ResetTimer();
    
    void Update()
    {
        if (TimesUp) return;
        
        _timer -= Time.deltaTime;
        
        if (_timer <= _chimeTime)
        {
            _chime = true;
            OnChimed?.Invoke();
            _chimeTime -= 1;
            _chime = false;
        }
        
        if (_timer <= 0.0f)
        {
            _timer = 0.0f;
            TimesUp = true;
        }
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        timerText.text = $"{_timer:F2}";
    }

    private void ResetTimer()
    {
        _timer = gameDuration;
        _chimeTime = gameDuration - 1.0f;
        TimesUp = false;
        UpdateUI();
    }
}
