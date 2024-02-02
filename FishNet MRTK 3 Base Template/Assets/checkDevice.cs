using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkDevice : MonoBehaviour
{
    public bool isSpectator = false;
    public GameObject deviceCheck;

   void Start()
    {
//#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        if (isSpectator)
        {
            deviceCheck.SetActive(true);
        }
        else
        {
            deviceCheck.SetActive(false);
        }
//#else
//        deviceCheck.SetActive(false);
//#endif
    }

}
