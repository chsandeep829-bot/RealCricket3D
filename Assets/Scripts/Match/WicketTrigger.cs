using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WicketTrigger : MonoBehaviour
{
    [SerializeField] private MatchManager matchManager;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        CricketBall ball = other.GetComponentInParent<CricketBall>();
        if (ball == null || ball.HasBeenHit || ball.DismissalRecorded || matchManager == null) return;

        // The ball's own DismissalRecorded flag is the only guard needed: every
        // delivery creates a new ball, so this trigger stays armed for the whole
        // match instead of firing once and switching itself off.
        ball.MarkDismissal();
        matchManager.RecordWicketOnLegalDelivery();
    }

    public void ResetWicket()
    {
        enabled = true;
    }
}
