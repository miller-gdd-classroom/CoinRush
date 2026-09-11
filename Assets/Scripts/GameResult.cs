public enum Outcome { Win, Tie }

public readonly struct GameResult
{
    public readonly Outcome Outcome;
    public readonly PlayerId Winner;
    public readonly int Score;

    public GameResult(Outcome outcome, PlayerId winner, int score)
    {
        Outcome = outcome;
        Winner = winner;
        Score = score;
    }
}
