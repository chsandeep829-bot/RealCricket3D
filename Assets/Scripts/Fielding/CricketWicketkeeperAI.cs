using UnityEngine;

/// <summary>
/// Tracks deliveries that pass the striker, shuffles laterally behind the stumps,
/// and plays a receiving or diving keeper pose. Catch/stumping scoring remains
/// owned by the existing wicket trigger systems to avoid duplicate dismissals.
/// </summary>
[DisallowMultipleComponent]
public sealed class CricketWicketkeeperAI : MonoBehaviour
{
    [SerializeField, Min(0.05f)] private float scanInterval = 0.08f;
    [SerializeField, Min(0.1f)] private float lateralSpeed = 5.5f;
    [SerializeField, Min(0f)] private float lateralLimit = 2.2f;
    [SerializeField, Min(0.1f)] private float reactionRange = 7f;
    [SerializeField, Min(0.1f)] private float diveThreshold = 1.15f;
    [SerializeField, Min(0.1f)] private float resetDelay = 0.8f;

    private CricketProceduralPlayerAnimation animationRig;
    private Vector3 homePosition;
    private float nextScan;
    private float nextReadyAction;
    private float lastThreatTime;
    private CricketBall trackedBall;
    private bool playedReceive;

    private void Awake()
    {
        homePosition = transform.position;
        animationRig = GetComponent<CricketProceduralPlayerAnimation>();
    }

    private void Update()
    {
        if (Time.time >= nextScan)
        {
            nextScan = Time.time + scanInterval;
            trackedBall = FindIncomingDelivery();
        }

        if (trackedBall == null)
        {
            ReturnToHome();
            return;
        }

        Vector3 ballPosition = trackedBall.transform.position;
        Rigidbody body = trackedBall.Body;
        Vector3 predicted = ballPosition;
        if (body != null)
        {
            Vector3 velocity = body.linearVelocity;
            float lead = Mathf.Clamp((homePosition.z - ballPosition.z) / Mathf.Max(4f, Mathf.Abs(velocity.z)), 0f, 0.32f);
            predicted += velocity * lead;
        }

        float lateral = Mathf.Clamp(predicted.x, homePosition.x - lateralLimit, homePosition.x + lateralLimit);
        Vector3 target = new Vector3(lateral, homePosition.y, homePosition.z);
        float offset = Mathf.Abs(lateral - homePosition.x);
        transform.position = Vector3.MoveTowards(transform.position, target, lateralSpeed * Time.deltaTime);

        if (Vector3.Distance(ballPosition, homePosition) <= reactionRange)
        {
            lastThreatTime = Time.time;
            if (!playedReceive && animationRig != null)
            {
                if (offset >= diveThreshold) animationRig.PlayWicketkeeperDive();
                else animationRig.PlayWicketkeeperReady();
                playedReceive = true;
            }
        }

        if (Vector3.Distance(ballPosition, transform.position) <= 1.1f &&
            !trackedBall.HasBeenHit && animationRig != null)
        {
            animationRig.PlayWicketkeeperCatch();
            playedReceive = true;
        }
    }

    private CricketBall FindIncomingDelivery()
    {
        CricketBall[] balls = FindObjectsByType<CricketBall>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        CricketBall best = null;
        float bestDistance = reactionRange * reactionRange;
        foreach (CricketBall ball in balls)
        {
            if (ball == null || ball.HasBeenHit || ball.DeliveryResolved ||
                ball.DismissalRecorded || ball.Body == null) continue;

            Vector3 velocity = ball.Body.linearVelocity;
            if (velocity.z >= -0.05f) continue;
            float distance = (ball.transform.position - homePosition).sqrMagnitude;
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            best = ball;
        }
        return best;
    }

    private void ReturnToHome()
    {
        transform.position = Vector3.MoveTowards(transform.position, homePosition, lateralSpeed * Time.deltaTime);
        if (Time.time - lastThreatTime > resetDelay)
        {
            playedReceive = false;
            if (animationRig != null) animationRig.SetRunning(false);
        }
    }
}
