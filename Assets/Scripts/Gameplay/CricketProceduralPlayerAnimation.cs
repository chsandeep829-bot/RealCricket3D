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
    [SerializeField] private Transform spine;
    [SerializeField] private Transform hips;

    private Quaternion leftArmRest, rightArmRest, leftLegRest, rightLegRest;
    private Quaternion leftForearmRest, rightForearmRest, batRest, spineRest, hipsRest;
    private bool running;
    private float actionTime;
    private int action;
    private CricketHumanoidAnimationBridge humanoidBridge;

    private void Start()
    {
        humanoidBridge = GetComponent<CricketHumanoidAnimationBridge>();
        leftUpperArm = FindPart(leftUpperArm, "LeftUpperArm");
        rightUpperArm = FindPart(rightUpperArm, "RightUpperArm");
        leftThigh = FindPart(leftThigh, "LeftThigh");
        rightThigh = FindPart(rightThigh, "RightThigh");
        leftForearm = FindPart(leftForearm, "LeftForearm");
        rightForearm = FindPart(rightForearm, "RightForearm");
        spine = FindPart(spine, "Spine");
        hips = FindPart(hips, "Hips");
        CacheRestPose();
    }

    private Transform FindPart(Transform current, string partName)
    {
        if (current != null) return current;
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
            if (child.name == partName) return child;
        return null;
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
        if (spine != null) spineRest = spine.localRotation;
        if (hips != null) hipsRest = hips.localRotation;
    }

    public void SetBat(Transform value)
    {
        bat = value;
        if (bat != null) batRest = bat.localRotation;
    }

    public void SetRunning(bool value)
    {
        running = value;
        if (humanoidBridge != null && humanoidBridge.HasAnimator)
        {
            humanoidBridge.SetRunning(value);
            return;
        }
        if (!running && action == 0) RestorePose();
    }

    public void PlayBattingSwing()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) { humanoidBridge.PlayBatting(); return; }
        action = 1; actionTime = 0f;
    }
    public void PlayBowlingAction()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) { humanoidBridge.PlayBowling(); return; }
        action = 2; actionTime = 0f;
    }
    public void PlayWicketkeeperCatch()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) { humanoidBridge.PlayKeeperCatch(); return; }
        action = 3; actionTime = 0f;
    }
    public void PlayWicketkeeperDive()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) { humanoidBridge.PlayKeeperDive(); return; }
        action = 4; actionTime = 0f;
    }
    public void PlayWicketkeeperReady()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) { humanoidBridge.PlayKeeperReady(); return; }
        action = 5; actionTime = 0f;
    }

    private void Update()
    {
        if (humanoidBridge != null && humanoidBridge.HasAnimator) return;
        if (action != 0)
        {
            actionTime += Time.deltaTime;
            float duration = action == 1 ? 0.46f : action == 2 ? 0.72f : action == 3 ? 0.42f : action == 4 ? 0.62f : 0.8f;
            float phase = Mathf.Clamp01(actionTime / duration);
            float arc = Mathf.Sin(phase * Mathf.PI);
            if (action == 1)
            {
                Rotate(spine, spineRest, new Vector3(-12f, 26f, 0f) * arc);
                Rotate(hips, hipsRest, new Vector3(-4f, 12f, 0f) * arc);
                Rotate(leftUpperArm, leftArmRest, new Vector3(-18f, 0f, -35f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(-92f, 0f, 48f) * arc);
                Rotate(rightForearm, rightForearmRest, new Vector3(-38f, 0f, 0f) * arc);

            }
            else if (action == 2)
            {
                Rotate(spine, spineRest, new Vector3(-22f, -32f, 0f) * arc);
                Rotate(hips, hipsRest, new Vector3(-8f, -16f, 0f) * arc);
                Rotate(leftUpperArm, leftArmRest, new Vector3(-65f, 0f, -22f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(105f, 0f, 28f) * arc);
                Rotate(rightForearm, rightForearmRest, new Vector3(-70f, 0f, 0f) * arc);
            }
            else if (action == 3 || action == 5)
            {
                Rotate(spine, spineRest, new Vector3(18f, 0f, 0f) * arc);
                Rotate(hips, hipsRest, new Vector3(14f, 0f, 0f) * arc);
                Rotate(leftUpperArm, leftArmRest, new Vector3(-52f, 0f, -25f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(-52f, 0f, 25f) * arc);
                Rotate(leftForearm, leftForearmRest, new Vector3(-25f, 0f, 0f) * arc);
                Rotate(rightForearm, rightForearmRest, new Vector3(-25f, 0f, 0f) * arc);
            }
            else
            {
                Rotate(spine, spineRest, new Vector3(8f, 0f, 0f) * arc);
                Rotate(hips, hipsRest, new Vector3(18f, 0f, 0f) * arc);
                Rotate(leftUpperArm, leftArmRest, new Vector3(-85f, 0f, -75f) * arc);
                Rotate(rightUpperArm, rightArmRest, new Vector3(-85f, 0f, 75f) * arc);
                Rotate(leftThigh, leftLegRest, new Vector3(35f, 0f, -25f) * arc);
                Rotate(rightThigh, rightLegRest, new Vector3(-20f, 0f, 20f) * arc);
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
        if (spine != null) spine.localRotation = spineRest;
        if (hips != null) hips.localRotation = hipsRest;
    }

    private static void Rotate(Transform part, Quaternion rest, Vector3 offset)
    {
        if (part != null) part.localRotation = rest * Quaternion.Euler(offset);
    }
}
