using UnityEngine;

// Switches the gameplay camera between the striker and a live struck ball.
public sealed class CricketMatchCameraDirector : MonoBehaviour
{
    [SerializeField] private CricketCameraFollow cameraFollow;
    [SerializeField] private Transform batterTarget;
    [SerializeField, Min(0.03f)] private float scanInterval = 0.08f;

    private float nextScan;\n    private Transform currentTarget;

    private void Start()
    {
        if (cameraFollow == null) cameraFollow = GetComponent<CricketCameraFollow>();
        if (cameraFollow != null && batterTarget != null)\n        {\n            currentTarget = batterTarget;\n            cameraFollow.SetTarget(batterTarget);\n        }
    }

    private void Update()
    {
        if (cameraFollow == null || Time.time < nextScan) return;
        nextScan = Time.time + scanInterval;

        CricketBall[] balls = FindObjectsByType<CricketBall>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        CricketBall liveHitBall = null;
        foreach (CricketBall ball in balls)
        {
            if (ball != null && ball.HasBeenHit && !ball.DeliveryResolved &&
                !ball.DismissalRecorded)
            {
                liveHitBall = ball;
                break;
            }
        }

        Transform desired = liveHitBall != null ? liveHitBall.transform : batterTarget;
        if (desired != null && cameraFollowTargetChanged(desired))
            cameraFollow.SetTarget(desired);
    }

    private bool cameraFollowTargetChanged(Transform desired)
    {
        return desired != null;
    }
}
