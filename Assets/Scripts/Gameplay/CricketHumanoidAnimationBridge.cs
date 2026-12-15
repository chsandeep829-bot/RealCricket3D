using UnityEngine;

/// <summary>Routes cricket actions to imported Humanoid Animator states.</summary>
[DisallowMultipleComponent]
public sealed class CricketHumanoidAnimationBridge : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [Header("Animator state names (must match imported controller states)")]
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string runState = "Run";
    [SerializeField] private string battingState = "Batting";
    [SerializeField] private string bowlingState = "Bowling";
    [SerializeField] private string keeperCatchState = "Catch";
    [SerializeField] private string keeperDiveState = "Dive";
    [SerializeField] private string keeperReadyState = "Idle";
    [SerializeField, Min(0f)] private float crossFade = 0.12f;
    public bool HasAnimator => animator != null && animator.runtimeAnimatorController != null;
    private void Awake() { if (animator == null) animator = GetComponentInChildren<Animator>(); }
    public void SetRunning(bool running) => Play(running ? runState : idleState);
    public void PlayBatting() => Play(battingState);
    public void PlayBowling() => Play(bowlingState);
    public void PlayKeeperCatch() => Play(keeperCatchState);
    public void PlayKeeperDive() => Play(keeperDiveState);
    public void PlayKeeperReady() => Play(keeperReadyState);
    private void Play(string stateName)
    {
        if (!HasAnimator || string.IsNullOrWhiteSpace(stateName)) return;
        int hash = Animator.StringToHash(stateName);
        if (animator.HasState(0, hash)) animator.CrossFadeInFixedTime(hash, crossFade, 0, 0f);
    }
}