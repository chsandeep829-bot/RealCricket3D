using UnityEngine;

// Switches the gameplay camera between the striker and a live struck ball.
public sealed class CricketMatchCameraDirector : MonoBehaviour
{
    [SerializeField] private CricketCameraFollow cameraFollow;
    [SerializeField] private Transform batterTarget;
    [SerializeField, Min(0.03f)] private float scanInterval = 0.08f;

    private float nextScan;
    private Transform currentTarget;\n    private bool gameplayCameraActive;

    private void Start()
    {
        if (cameraFollow == null) cameraFollow = GetComponent<CricketCameraFollow>();
        if (cameraFollow == null) cameraFollow = GetComponent<CricketCameraFollow>();\n        gameplayCameraActive = false;\n        if (cameraFollow != null) cameraFollow.enabled = false;\n        transform.position = new Vector3(0f, 24f, -34f);\n        transform.rotation = Quaternion.LookRotation(new Vector3(0f, 1.2f, 0f) - transform.position, Vector3.up);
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
        SetTarget(liveHitBall != null ? liveHitBall.transform : batterTarget);
    }

    public void ActivateGameplayCamera()\n    {\n        gameplayCameraActive = true;\n        if (cameraFollow != null) cameraFollow.enabled = true;\n        SetTarget(batterTarget);\n    }\n\n    private void SetTarget(Transform desired)
    {
        if (desired == null || desired == currentTarget || cameraFollow == null) return;
        currentTarget = desired;
        cameraFollow.SetTarget(desired);
    }
}