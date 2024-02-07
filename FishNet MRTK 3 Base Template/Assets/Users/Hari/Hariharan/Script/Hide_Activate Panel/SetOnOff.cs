using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOnOff : MonoBehaviour // to activate or deactivate when needed - works both way
{
    [SerializeField]
    private GameObject onOff;
   
    public void SetOnOffObject()
    {
        onOff.SetActive(!onOff.activeSelf);
    }
}
