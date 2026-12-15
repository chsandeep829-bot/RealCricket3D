using UnityEngine;

public class FielderAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 7f;
    [SerializeField, Min(0.1f)] private float turnSpeed = 8f;
    [SerializeField, Min(0.1f)] private float pickupDistance = 1.2f;
    [SerializeField] private float groundHeight = 0f;

    [Header("Interception")]
    [SerializeField, Range(0f, 0.8f)] private float predictionLeadTime = 0.28f;
    [SerializeField, Min(0f)] private float maximumPredictionDistance = 3.5f;

    private CricketProceduralPlayerAnimation proceduralAnimation;
    private CricketBall targetBall;
    private bool collected;

    public bool IsBusy => targetBall != null && !collected;

    private void Awake()
    {
        proceduralAnimation = GetComponent<CricketProceduralPlayerAnimation>();
    }

    public void Chase(CricketBall ball)
    {
        if (ball == null) return;
        targetBall = ball;
        collected = false;
        if (proceduralAnimation != null) proceduralAnimation.SetRunning(true);
    }

    public void StopChasing()
    {
        targetBall = null;
        collected = false;
        if (proceduralAnimation != null) proceduralAnimation.SetRunning(false);
    }

    private void Update()
    {
        if (targetBall == null || collected || targetBall.DeliveryResolved ||
            targetBall.DismissalRecorded)
        {
            if (proceduralAnimation != null) proceduralAnimation.SetRunning(false);
            targetBall = null;
            collected = false;
            return;
        }

        Vector3 target = GetInterceptionPoint();
        Vector3 flatPosition = transform.position;
        flatPosition.y = groundHeight;
        Vector3 delta = target - flatPosition;

        if (delta.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        Vector3 ballGroundPosition = targetBall.transform.position;
        ballGroundPosition.y = groundHeight;
        float distanceToBall = Vector3.Distance(flatPosition, ballGroundPosition);

        if (distanceToBall <= pickupDistance)
        {
            collected = true;
            if (proceduralAnimation != null) proceduralAnimation.SetRunning(false);
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(flatPosition, target, moveSpeed * Time.deltaTime);
        nextPosition.y = groundHeight;
        transform.position = nextPosition;
    }

    private Vector3 GetInterceptionPoint()
    {
        Vector3 ballPosition = targetBall.transform.position;
        Vector3 predicted = ballPosition;

        Rigidbody ballBody = targetBall.Body;
        if (ballBody != null && predictionLeadTime > 0f)
        {
            Vector3 horizontalVelocity = ballBody.linearVelocity;
            horizontalVelocity.y = 0f;
            Vector3 lead = Vector3.ClampMagnitude(
                horizontalVelocity * predictionLeadTime, maximumPredictionDistance);
            predicted += lead;
        }

        predicted.y = groundHeight;
        return predicted;
    }
}
