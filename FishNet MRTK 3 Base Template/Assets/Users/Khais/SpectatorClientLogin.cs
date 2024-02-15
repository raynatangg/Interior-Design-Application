using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Managing;
using FishNet.Component.Spawning;
using FishNet.Object;
using System;
using FishNet.CustomFishNet;
using FishNet.Transporting;

public class SpectatorClientLogin : SingletonNetworkBehaviour<SpectatorClientLogin>
{
    //public bool isSpectator = false;
    public checkDevice checkDeviceScript;

    public GameObject MRTKhand1;
    public GameObject MRTKhand2;
    public GameObject MRTKhand3;

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (checkDeviceScript.isSpectator)
        {
            PlayerButton.Instance.OnCallPlayerListRequest();
            MRTKhand1.SetActive(false); 
            MRTKhand2.SetActive(false);
            MRTKhand3.SetActive(false);

        }
    }
}
