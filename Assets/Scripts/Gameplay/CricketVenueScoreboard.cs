using UnityEngine;

// Keeps the in-ground broadcast board synchronized with the live innings.
public sealed class CricketVenueScoreboard : MonoBehaviour
{
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private TextMesh display;

    private void Start()
    {
        if (matchManager == null) matchManager = FindFirstObjectByType<MatchManager>();
        if (display == null) display = GetComponent<TextMesh>();
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (matchManager == null || display == null) return;
        display.text = matchManager.BattingTeamName + "  " +
            matchManager.Runs.ToString("000") + "/" + matchManager.Wickets +
            "   " + matchManager.Overs + "." + matchManager.BallsInOver +
            "   " + matchManager.Format;
    }
}
