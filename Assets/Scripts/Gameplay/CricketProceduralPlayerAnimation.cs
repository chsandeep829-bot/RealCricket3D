using UnityEngine;

// Lightweight articulated animation for the procedural player rig.
// Production projects can replace this component with authored Mecanim clips.
public sealed class CricketProceduralPlayerAnimation : MonoBehaviour
{
    [SerializeField] private Transform leftUpperArm;
    [SerializeField] private Transform rightUpperArm;
    [SerializeField] private Transform leftThigh;
    [SerializeField] private Transform rightThigh;
    [SerializeField] private Transform leftForearm;
    [SerializeField] private Transform rightForearm;
    [SerializeField] private Transform bat;

    private Quaternion leftArmRest, rightArmRest, leftLegRest, rightLegRest;
    private Quaternion leftForearmRest, rightForearmRest, batRest;
    private bool running;
    private float actionTime;
    private int action;

    private void Awake()
    {
        leftUpperArm = FindPart(leftUpperArm, "LeftUpperArm");
        rightUpperArm = FindPart(rightUpperArm, "RightUpperArm");
        leftThigh = FindPart(leftThigh, "LeftThigh");
        rightThigh = FindPart(rightThigh, "RightThigh");
        leftForearm = FindPart(leftForearm, "LeftForearm");
        rightForearm = FindPart(rightForearm, "RightForearm");
        CacheRestPose();
    }

    private Transform FindPart(Transform current, string partName)
    {
        return current != null ? current : transform.Find(partName);
    }

    private void CacheRestPose()
    {
        if (leftUpperArm != null) leftArmRest = leftUpperArm.localRotation;
        if (rightUpperArm != null) rightArmRest = rightUpperArm.localRotation;
        if (leftThigh != null) leftLegRest = leftThigh.localRotation;
        if (rightThigh != null) rightLegRest = rightThigh.localRotation;
        if (leftForearm != null) leftForearmRest = leftForearm.localRotation;
        if (rightForearm != null) rightForearmRest = rightForearm.localRotation;
        if (bat != null) batRest = bat.localRotation;
    }

    public void SetBat(Transform value)
    {
        bat = value;
        if (bat != null) batRest = bat.localRotation;
    }

    public void SetRunning(bool value)
    {
        running = value;
        if (!running && action == 0) RestorePose();
    }

    public void PlayBattingSwing() { action = 1; actionTime = 0f; }
    public void PlayBowlingAction() { action = 2; actionTime = 0f; }

    private void Update()
    {
        if (action != 0)
        {
            actionTime += Time.deltaTime;
            float duration = action == 1 ? 0.46f : 0.72f;
            float phase = Mathf.Clamp01(actionTime / duration);
            float arc = Mathf.Sin(phase * Mathf.PI);
            if (action == 1)
            {
                Rotate(leftUpperArm, leftArmRest, new Vector3(-18f, 0f, -35f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(-92f, 0f, 48f) * arc);
                Rotate(rightForearm, rightForearmRest, new Vector3(-38f, 0f, 0f) * arc);
                if (bat != null) bat.localRotation = batRest * Quaternion.Euler(-78f * arc, 0f, -16f * arc);
            }
            else
            {
                Rotate(leftUpperArm, leftArmRest, new Vector3(-65f, 0f, -22f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(105f, 0f, 28f) * arc);
                Rotate(rightForearm, rightForearmRest, new Vector3(-70f, 0f, 0f) * arc);
            }
            if (phase >= 1f)
            {
                action = 0;
                if (!running) RestorePose();
            }
            return;
        }

        if (running)
        {
            float swing = Mathf.Sin(Time.time * 10f) * 32f;
            Rotate(leftThigh, leftLegRest, new Vector3(swing, 0f, 0f));
            Rotate(rightThigh, rightLegRest, new Vector3(-swing, 0f, 0f));
            Rotate(leftUpperArm, leftArmRest, new Vector3(-swing * 0.7f, 0f, 0f));
            Rotate(rightUpperArm, rightArmRest, new Vector3(swing * 0.7f, 0f, 0f));
        }
    }

    private void RestorePose()
    {
        Rotate(leftUpperArm, leftArmRest, Vector3.zero);
        Rotate(rightUpperArm, rightArmRest, Vector3.zero);
        Rotate(leftThigh, leftLegRest, Vector3.zero);
        Rotate(rightThigh, rightLegRest, Vector3.zero);
        Rotate(leftForearm, leftForearmRest, Vector3.zero);
        Rotate(rightForearm, rightForearmRest, Vector3.zero);
        if (bat != null) bat.localRotation = batRest;
    }

    private static void Rotate(Transform part, Quaternion rest, Vector3 offset)
    {
        if (part != null) part.localRotation = rest * Quaternion.Euler(offset);
    }
}
