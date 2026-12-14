using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PlayerAttack : MonoBehaviour
{
    public float duration;
    public HitZone hitZone;
    
    public UnityEvent onStart;
    public UnityEvent onFail;
    public UnityEvent onEnd;

    private Coroutine _attackCoroutine;

    public void TryAttack()
    {
        if (_attackCoroutine != null)
        {
            Debug.Log("AlreadyAttacking");
            onFail?.Invoke();
            return;
        }

        _attackCoroutine = StartCoroutine(AttackCoroutine());
    }

    private IEnumerator AttackCoroutine()
    {
        hitZone.Activate();
        onStart?.Invoke();
        yield return new WaitForSeconds(duration);
        hitZone.Deactivate();
        onEnd?.Invoke();
        _attackCoroutine = null;
    }
}
