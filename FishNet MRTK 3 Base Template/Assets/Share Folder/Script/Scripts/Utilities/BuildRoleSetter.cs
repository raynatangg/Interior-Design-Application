using System.Collections;
using UnityEngine.Events;
using UnityEngine;

//#if UNITY_EDITOR
//using ParrelSync;
//#endif


public class BuildRoleSetter : MonoBehaviour
{
    [HideInInspector]
    public bool isServer;
    public UnityEvent serverEvents;
    public UnityEvent clientEvents;

    private void Awake()
    {
#if UNITY_STANDALONE_WIN
        isServer = true;
#endif

#if UNITY_WSA
            isServer = false;
#endif


//#if UNITY_EDITOR
//        if (ClonesManager.IsClone())
//            isServer = false;
//        else
//            isServer = true;
//#endif

        if (isServer)
                InvokeServerEvents();
            else
                InvokeClientEvents();
    }

    public void InvokeServerEvents()
    {
        serverEvents.Invoke();
    }

    public void InvokeClientEvents()
    {
        clientEvents.Invoke();
    }
}
