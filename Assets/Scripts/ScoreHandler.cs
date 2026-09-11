using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    [SerializeField] private CollectEventChannelSO collectEventChannel;
    [SerializeField] private int maxPlayers = 2;

    private int[] scores;
    public static event System.Action<PlayerId, int> Collected;

    void OnEnable()
    {
        collectEventChannel.OnCollect += HandleScore;
        GameManager.OnRestart += ResetScores;
    }

    void OnDisable()
    {
        collectEventChannel.OnCollect -= HandleScore;
        GameManager.OnRestart -= ResetScores;
    }
    void Awake() => scores = new int[maxPlayers];
    void Start() => ResetScores();


    private void HandleScore(CollectEvent e)
    {
        int i = e.Player.Index;
        if (i < 0 || i >= scores.Length) return;
        
        int previousScore = scores[i];
        scores[i] = Mathf.Max(0, previousScore + e.Amount);
        Collected?.Invoke(e.Player, scores[i]);
    }
    private void ResetScores()
    {
        System.Array.Clear(scores, 0, scores.Length);
        for (int i = 0; i < scores.Length; i++)
        {
            Collected?.Invoke(new PlayerId(i), 0);
        }
    }

    public GameResult GetResult()
    {
        int best = 0;
        bool tied = false;

        for (int i = 1; i < scores.Length; i++)
        {
            print(scores[i]);
            if (scores[i] > scores[best])
            {
                best = i;
                tied = false;
            }
            else if (scores[i] == scores[best])
            {
                tied = true;
            }
        }
        
        return tied 
            ? new GameResult(Outcome.Tie, default, scores[best])
            : new GameResult(Outcome.Win, new PlayerId(best + 1), scores[best]);
    }
}
