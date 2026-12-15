using UnityEngine;

public enum CricketDeliveryType
{
    Fast,
    Swing,
    OffSpin,
    LegSpin,
    Yorker,
    Bouncer
}

public class BowlingController : MonoBehaviour
{
    [Header("Delivery")]
    [SerializeField] private CricketBall ballPrefab;
    [SerializeField] private Transform releasePoint;
    [SerializeField] private CricketProceduralPlayerAnimation playerAnimation;
    [SerializeField, Min(1f)] private float deliverySpeed = 25f;
    [SerializeField] private Vector3 deliveryDirection = Vector3.forward;

    [Header("Delivery Variations")]
    [SerializeField] private CricketDeliveryType selectedDelivery = CricketDeliveryType.Fast;
    [SerializeField, Min(1f)] private float fastSpeed = 29f;
    [SerializeField, Min(1f)] private float swingSpeed = 26f;
    [SerializeField, Min(1f)] private float spinSpeed = 19f;
    [SerializeField, Min(1f)] private float yorkerSpeed = 28f;
    [SerializeField, Min(1f)] private float bouncerSpeed = 27f;
    [SerializeField, Min(0f)] private float swingAmount = 0.22f;
    [SerializeField, Min(0f)] private float spinAmount = 24f;

    public CricketDeliveryType SelectedDelivery => selectedDelivery;

    private void Update()
    {
        // Editor test input. Mobile UI buttons should call BowlDelivery().
        if (Input.GetKeyDown(KeyCode.B))
            BowlDelivery();
    }

    public void SelectFast() => SelectDelivery(CricketDeliveryType.Fast);
    public void SelectSwing() => SelectDelivery(CricketDeliveryType.Swing);
    public void SelectOffSpin() => SelectDelivery(CricketDeliveryType.OffSpin);
    public void SelectLegSpin() => SelectDelivery(CricketDeliveryType.LegSpin);
    public void SelectYorker() => SelectDelivery(CricketDeliveryType.Yorker);
    public void SelectBouncer() => SelectDelivery(CricketDeliveryType.Bouncer);

    public void SelectDelivery(CricketDeliveryType type)
    {
        selectedDelivery = type;
        switch (type)
        {
            case CricketDeliveryType.Swing: deliverySpeed = swingSpeed; break;
            case CricketDeliveryType.OffSpin:
            case CricketDeliveryType.LegSpin: deliverySpeed = spinSpeed; break;
            case CricketDeliveryType.Yorker: deliverySpeed = yorkerSpeed; break;
            case CricketDeliveryType.Bouncer: deliverySpeed = bouncerSpeed; break;
            default: deliverySpeed = fastSpeed; break;
        }
    }

    public void BowlDelivery()
    {
        if (ballPrefab == null || releasePoint == null)
        {
            Debug.LogWarning("Assign Ball Prefab and Release Point on BowlingController.");
            return;
        }

        if (playerAnimation != null) playerAnimation.PlayBowlingAction();

        CricketBall ball = Instantiate(ballPrefab, releasePoint.position, releasePoint.rotation);
        Vector3 direction = releasePoint.TransformDirection(deliveryDirection.normalized);

        switch (selectedDelivery)
        {
            case CricketDeliveryType.Swing:
                direction += releasePoint.right * swingAmount;
                break;
            case CricketDeliveryType.Yorker:
                direction += Vector3.down * 0.12f;
                break;
            case CricketDeliveryType.Bouncer:
                direction += Vector3.up * 0.12f;
                break;
        }

        ball.Bowl(direction.normalized * deliverySpeed);

        Rigidbody body = ball.Body;
        if (body == null) return;

        switch (selectedDelivery)
        {
            case CricketDeliveryType.Swing:
                body.angularVelocity = releasePoint.forward * spinAmount;
                break;
            case CricketDeliveryType.OffSpin:
                body.angularVelocity = -releasePoint.up * spinAmount;
                break;
            case CricketDeliveryType.LegSpin:
                body.angularVelocity = releasePoint.up * spinAmount;
                break;
        }
    }

    public void SetDeliverySpeed(float speed)
    {
        deliverySpeed = Mathf.Max(1f, speed);
    }
}
