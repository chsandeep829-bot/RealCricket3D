using UnityEngine;

// Keeps the in-ground broadcast board synchronized with the live innings.
public sealed class CricketVenueScoreboard : MonoBehaviour
{
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private TextMesh display;
    [SerializeField, Min(0.05f)] private float refreshInterval = 0.2f;

    private float nextRefresh;
    private string lastDisplayedText;

    private void Start()
    {
        if (matchManager == null) matchManager = FindFirstObjectByType<MatchManager>();
        if (display == null) display = GetComponent<TextMesh>();
        Refresh();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + Mathf.Max(0.05f, refreshInterval);
        Refresh();
    }

    private void Refresh()
    {
        if (matchManager == null || display == null) return;

        int legalBalls = matchManager.LegalBalls;
        float currentRunRate = legalBalls > 0
            ? matchManager.Runs * 6f / legalBalls
            : 0f;

        string score = matchManager.BattingTeamName + "   " +
            matchManager.Runs.ToString("000") + "/" + matchManager.Wickets +
            "   " + matchManager.Overs + "." + matchManager.BallsInOver +
            "/" + matchManager.MaxOvers;

        string details = "INNINGS " + matchManager.InningsNumber + "/" +
            matchManager.InningsCount + "   CRR " + currentRunRate.ToString("0.00");

        if (matchManager.Target > 0)
        {
            int ballsRemaining = Mathf.Max(0, matchManager.MaxOvers * 6 - legalBalls);
            float requiredRunRate = ballsRemaining > 0
                ? Mathf.Max(0, matchManager.Target - matchManager.Runs) * 6f / ballsRemaining
                : 0f;
            details += "\nTARGET " + matchManager.Target +
                "   NEED " + Mathf.Max(0, matchManager.Target - matchManager.Runs) +
                "   RRR " + requiredRunRate.ToString("0.00");
        }

        if (matchManager.IsMatchCompleted)
            details += "\n" + matchManager.MatchResultText;
        else if (matchManager.IsInningsCompleted)
            details += "\nINNINGS COMPLETE";

        string nextText = score + "\n" + details;
        if (nextText == lastDisplayedText) return;

        display.text = nextText;
        lastDisplayedText = nextText;
    }
}
