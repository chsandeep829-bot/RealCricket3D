using UnityEngine;

// Switches the gameplay camera between the striker and a live struck ball.
public sealed class CricketMatchCameraDirector : MonoBehaviour
{
    [SerializeField] private CricketCameraFollow cameraFollow;
    [SerializeField] private Transform batterTarget;
    [SerializeField, Min(0.03f)] private float scanInterval = 0.08f;

    private float nextScan;
    private Transform currentTarget;
    private bool gameplayCameraActive;

    private void Start()
    {
        if (cameraFollow == null) cameraFollow = GetComponent<CricketCameraFollow>();
        gameplayCameraActive = false;
        if (cameraFollow != null) cameraFollow.enabled = false;
        transform.position = new Vector3(0f, 24f, -34f);
        transform.rotation = Quaternion.LookRotation(new Vector3(0f, 1.2f, 0f) - transform.position, Vector3.up);
    }

    private void Update()
    {
        if (!gameplayCameraActive || cameraFollow == null || Time.time < nextScan) return;
        nextScan = Time.time + scanInterval;
        CricketBall[] balls = FindObjectsByType<CricketBall>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        CricketBall liveHitBall = null;
        foreach (CricketBall ball in balls)
        {
            if (ball != null && ball.HasBeenHit && !ball.DeliveryResolved && !ball.DismissalRecorded)
            {
                liveHitBall = ball;
                break;
            }
        }
        bool followingShot = liveHitBall != null;
        cameraFollow.SetBroadcastShotMode(followingShot);
        SetTarget(followingShot ? liveHitBall.transform : batterTarget);
    }

    public void ActivateGameplayCamera()
    {
        gameplayCameraActive = true;
        if (cameraFollow != null) cameraFollow.enabled = true;
        if (cameraFollow != null)
        {
            cameraFollow.SetBroadcastShotMode(false);
            SetTarget(batterTarget);
        }
    }

    private void SetTarget(Transform desired)
    {
        if (desired == null || desired == currentTarget || cameraFollow == null) return;
        currentTarget = desired;
        cameraFollow.SetTarget(desired);
    }
}