using UnityEngine;
using UnityEngine.Events;

public class AnimationEventBroadcaster : MonoBehaviour
{
    [Header("Locomotion")]
    [Tooltip("Fired when the character steps on the ground")]
    public UnityEvent OnStep;

    [Header("Skills")]
    [Tooltip("Fired when attack 1 starts")]
    public UnityEvent OnAttack1Startup;
    [Tooltip("Fired when attack 1 becomes active")]
    public UnityEvent OnAttack1Active;
    [Tooltip("Fired when attack 1 recovers")]
    public UnityEvent OnAttack1Recovery;
    [Tooltip("Fired when block becomes active")]
    public UnityEvent OnBlockActive;

    public void Step()
    {
        OnStep?.Invoke();
    }

    public void Attack1Startup()
    {
        OnAttack1Startup?.Invoke();
    }

    public void Attack1Active()
    {
        OnAttack1Active?.Invoke();
    }

    public void Attack1Recovery()
    {
        OnAttack1Recovery?.Invoke();
    }

    public void BlockActive()
    {
        OnBlockActive?.Invoke();
    }
}
