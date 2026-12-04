using UnityEngine;

/// <summary>
/// Lightweight cricket-ball flight forces. Uses Rigidbody forces so bowling spin
/// and struck-ball rotation can influence flight without replacing Unity collision physics.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public sealed class CricketBallAerodynamics : MonoBehaviour
{
    [Header("Air")]
    [SerializeField, Min(0f)] private float quadraticDrag = 0.0009f;
    [SerializeField, Min(0f)] private float magnusCoefficient = 0.000018f;
    [SerializeField, Min(0f)] private float maxMagnusAcceleration = 5.5f;
    [SerializeField, Min(0f)] private float minimumSpeed = 2f;
    [SerializeField, Min(0f)] private float maximumSpeed = 65f;
    [SerializeField] private bool applyOnlyAboveMinimumSpeed = true;

    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (body == null || body.isKinematic) return;

        Vector3 velocity = body.linearVelocity;
        float speed = velocity.magnitude;
        if (speed < minimumSpeed || speed > maximumSpeed) return;

        // Quadratic drag is intentionally small; Unity gravity and collision response
        // remain authoritative for bounce, roll and ground contact.
        if (quadraticDrag > 0f)
            body.AddForce(-velocity * (speed * quadraticDrag), ForceMode.Acceleration);

        // Magnus force: spin axis crossed with travel direction. This gives swing/spin
        // profiles visible lateral movement while keeping the effect bounded for mobile.
        if (magnusCoefficient > 0f && body.angularVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 magnusAcceleration =
                Vector3.Cross(body.angularVelocity, velocity) * magnusCoefficient;
            magnusAcceleration = Vector3.ClampMagnitude(
                magnusAcceleration, maxMagnusAcceleration);
            body.AddForce(magnusAcceleration, ForceMode.Acceleration);
        }
    }

    public void Configure(float drag, float magnus, float maxAcceleration)
    {
        quadraticDrag = Mathf.Max(0f, drag);
        magnusCoefficient = Mathf.Max(0f, magnus);
        maxMagnusAcceleration = Mathf.Max(0f, maxAcceleration);
    }
}
