using UnityEngine;

public class ShotSelectionController : MonoBehaviour
{
    public enum ShotType { Defensive, Drive, CoverDrive, Pull, Cut, Sweep, Lofted, Stroke, Push, Leave }

    [Header("References")]
    [SerializeField] private BattingController battingController;
    [SerializeField] private Transform shotDirection;

    [Header("Shot Tuning")]
    [SerializeField, Range(-80f, 80f)] private float aimAngle = 0f;
    [SerializeField, Min(0f)] private float loftAngle = 12f;
    [SerializeField, Range(0.1f, 1.5f)] private float defensivePower = 0.35f;
    [SerializeField, Range(0.1f, 1.5f)] private float drivePower = 1f;
    [SerializeField, Range(0.1f, 1.5f)] private float attackingPower = 1.15f;
    [SerializeField, Range(0.1f, 1.5f)] private float touchPower = 0.55f;

    public ShotType SelectedShot { get; private set; } = ShotType.Drive;
    public float SelectedLoftAngle => loftAngle;
    public float SelectedAimAngle => aimAngle;
    public bool IsLeaveSelected => SelectedShot == ShotType.Leave;

    public void SelectDefensive() => Select(ShotType.Defensive);
    public void SelectDrive() => Select(ShotType.Drive);
    public void SelectCoverDrive() => Select(ShotType.CoverDrive);
    public void SelectPull() => Select(ShotType.Pull);
    public void SelectCut() => Select(ShotType.Cut);
    public void SelectSweep() => Select(ShotType.Sweep);
    public void SelectLofted() => Select(ShotType.Lofted);
    public void SelectStroke() => Select(ShotType.Stroke);
    public void SelectPush() => Select(ShotType.Push);
    public void SelectLeave() => Select(ShotType.Leave);

    public void SetAim(float normalizedAim)
    {
        aimAngle = Mathf.Lerp(-80f, 80f, Mathf.Clamp01((normalizedAim + 1f) * 0.5f));
        ApplyAim();
    }

    /// <summary>A swipe aims and plays the selected shot.</summary>
    public void PlaySwipeShot(Vector2 swipe)
    {
        if (IsLeaveSelected) return;
        aimAngle = Mathf.Clamp(swipe.x, -1f, 1f) * 70f;
        ApplyAim();
        PlaySelectedShot();
    }

    public void PlaySelectedShot()
    {
        if (IsLeaveSelected) return;
        ApplyAim();
        if (battingController != null) battingController.Swing();
    }

    private void Select(ShotType shot)
    {
        SelectedShot = shot;
        switch (shot)
        {
            case ShotType.Defensive:
                loftAngle = 2f;
                SetPower(defensivePower);
                break;
            case ShotType.Drive:
                loftAngle = 10f;
                SetPower(drivePower);
                break;
            case ShotType.CoverDrive:
                loftAngle = 14f;
                aimAngle = -25f;
                SetPower(drivePower);
                break;
            case ShotType.Pull:
                loftAngle = 18f;
                aimAngle = 35f;
                SetPower(attackingPower);
                break;
            case ShotType.Cut:
                loftAngle = 8f;
                aimAngle = 55f;
                SetPower(drivePower);
                break;
            case ShotType.Sweep:
                loftAngle = 5f;
                aimAngle = 70f;
                SetPower(touchPower);
                break;
            case ShotType.Lofted:
                loftAngle = 38f;
                SetPower(attackingPower);
                break;
            case ShotType.Stroke:
                loftAngle = 10f;
                aimAngle = 0f;
                SetPower(drivePower);
                break;
            case ShotType.Push:
                loftAngle = 3f;
                aimAngle = 0f;
                SetPower(touchPower);
                break;
            case ShotType.Leave:
                loftAngle = 0f;
                SetPower(1f);
                break;
        }
        ApplyAim();
    }

    private void SetPower(float power)
    {
        if (battingController != null)
            battingController.SetShotPowerMultiplier(power);
    }

    private void ApplyAim()
    {
        if (shotDirection == null) return;
        shotDirection.localRotation = Quaternion.Euler(-loftAngle, aimAngle, 0f);
    }
}
