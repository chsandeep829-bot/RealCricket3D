using UnityEngine;
using UnityEngine.Events;

public class FielderAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 7f;
    [SerializeField, Min(0.1f)] private float turnSpeed = 8f;
    [SerializeField, Min(0.1f)] private float pickupDistance = 1.2f;
    [SerializeField] private float groundHeight = 0f;
    [SerializeField] private CricketPlayerAnimator playerAnimator;

    [Header("Events")]
    [SerializeField] private UnityEvent onBallCollected;

    private CricketBall targetBall;
    private bool collected;

    public bool IsBusy => targetBall != null && !collected;

    private void Awake()
    {
        if (playerAnimator == null)
            playerAnimator = GetComponent<CricketPlayerAnimator>();
    }

    public void Chase(CricketBall ball)
    {
        if (ball == null) return;
        targetBall = ball;
        collected = false;
    }

    public void StopChasing()
    {
        targetBall = null;
        collected = false;
        if (playerAnimator != null) playerAnimator.ResetMotion();
    }

    private void Update()
    {
        if (targetBall == null || collected)
        {
            if (playerAnimator != null) playerAnimator.ResetMotion();
            return;
        }

        // Measure chase distance on the configured field plane, but preserve the
        // fielder root's actual height. This prevents a root at y=0 from drifting
        // vertically toward a groundHeight value used only for planar calculations.
        Vector3 targetOnPlane = targetBall.transform.position;
        targetOnPlane.y = groundHeight;

        Vector3 positionOnPlane = transform.position;
        positionOnPlane.y = groundHeight;

        Vector3 delta = targetOnPlane - positionOnPlane;
        float distance = delta.magnitude;

        if (distance > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        if (distance > pickupDistance)
        {
            Vector3 movementTarget = new Vector3(
                targetOnPlane.x, transform.position.y, targetOnPlane.z);
            Vector3 previousPosition = transform.position;
            transform.position = Vector3.MoveTowards(
                previousPosition, movementTarget, moveSpeed * Time.deltaTime);

            if (playerAnimator != null)
                playerAnimator.SetMovementSpeed(moveSpeed > 0f ? 1f : 0f);
            return;
        }

        collected = true;
        if (playerAnimator != null) playerAnimator.ResetMotion();
        onBallCollected?.Invoke();
    }
}
