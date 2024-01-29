using System.Collections;
using UnityEngine.Events;
using UnityEngine;

public class OnEnableEvents : MonoBehaviour
{
    public float onEnableDelay;

    [Space(10)]

    public UnityEvent OnEnableEvent;
    public UnityEvent OnEnableEventDelay;
    public UnityEvent OnDisableEvent;

    private void OnEnable()
    {
        OnEnableEvent.Invoke();

        StartCoroutine(OnEnableDelayCoroutine());
    }

    private void OnDisable()
    {
        OnDisableEvent.Invoke();
    }

    IEnumerator OnEnableDelayCoroutine()
    {
        yield return new WaitForSeconds(onEnableDelay);
        OnEnableEventDelay.Invoke();
    }
}
