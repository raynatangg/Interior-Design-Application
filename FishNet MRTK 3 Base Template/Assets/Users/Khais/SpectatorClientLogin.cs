using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
