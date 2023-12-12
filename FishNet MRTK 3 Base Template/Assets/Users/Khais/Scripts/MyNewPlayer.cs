using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FishNet.Object;
using FishNet.Connection;
using FishNet.Component.Transforming;
using System;
using FishNet.Object.Synchronizing;

public class MyNewPlayer : SingletonNetworkBehaviour<MyNewPlayer>
{
    public override void OnStartClient()
    {
        base.OnStartClient();

        PlayerNameTracker.Instance.OnNameChange += PlayerNameTracker_OnNameChange;
       //PlayerNameTracker.SetName(IntroductionSequence.Instance.playerName);

    }
    public override void OnStopClient()
    {
        base.OnStopClient();
        PlayerNameTracker.Instance.OnNameChange -= PlayerNameTracker_OnNameChange;
    }
    private void PlayerNameTracker_OnNameChange(NetworkConnection arg1, string arg2)
    {
        if (arg1 != base.Owner)
            return;

        SetName();
    }

    public void SetName()
    {
        string result = null;

        if (base.Owner.IsValid)
            result = PlayerNameTracker.Instance.GetPlayerName(base.Owner);

        if (string.IsNullOrEmpty(result))
            result = "Unnamed User";

        if ((IsServer && IsOwner) || (base.Owner.ClientId == 0))
            this.gameObject.name = "PlayerPrefab (Server)";
        else
            this.gameObject.name = "PlayerPrefab (" + result + ")";

       // playerNameLabel.text = result;
    }

    public string GetName()
    {
        string result = "";

        if (base.Owner.IsValid)
            result = PlayerNameTracker.Instance.GetPlayerName(base.Owner);

        return result;
    }
}
