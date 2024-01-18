using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOnOff : MonoBehaviour // when clicked
{
    [SerializeField]
    private GameObject onOff;
   
    public void SetOnOffObject()
    {
        onOff.SetActive(!onOff.activeSelf);
    }
}
