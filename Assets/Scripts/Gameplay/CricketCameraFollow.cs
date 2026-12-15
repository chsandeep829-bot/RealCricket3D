using UnityEngine;

public class CricketCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 battingOffset = new Vector3(0f, 4.8f, -7.5f);
    [SerializeField] private Vector3 broadcastOffset = new Vector3(-7.5f, 8.5f, -11f);
    [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.24f;
    [SerializeField, Min(0.1f)] private float lookHeight = 1.2f;
    [SerializeField, Min(30f)] private float battingFov = 48f;
    [SerializeField, Min(30f)] private float broadcastFov = 58f;

    private Vector3 velocity;
    private Camera cachedCamera;
    private bool trackingBall;

    private void Awake()
    {
        cachedCamera = GetComponent<Camera>();
        if (cachedCamera != null) cachedCamera.fieldOfView = battingFov;
    }

    public void SetTarget(Transform newTarget) => target = newTarget;

    public void SetBroadcastShotMode(bool enabled)
    {
        trackingBall = enabled;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 offset = trackingBall ? broadcastOffset : battingOffset;
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref velocity, positionSmoothTime);

        Vector3 lookPoint = target.position + Vector3.up * (trackingBall ? 0.35f : lookHeight);
        Vector3 lookDirection = lookPoint - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 8f * Time.deltaTime);
        }

        if (cachedCamera != null)
            cachedCamera.fieldOfView = Mathf.Lerp(cachedCamera.fieldOfView,
                trackingBall ? broadcastFov : battingFov, 4f * Time.deltaTime);
    }
}
