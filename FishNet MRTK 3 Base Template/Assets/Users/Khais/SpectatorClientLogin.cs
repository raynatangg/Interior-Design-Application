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
    public bool isSpectator = false;
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (isSpectator)
        {
            PlayerButton.Instance.OnCallPlayerListRequest();
            
        }
    }
}
