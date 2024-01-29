using FishNet;
using FishNet.Connection;
using FishNet.Object.Synchronizing;
using SEEL.InteriorDesign;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameDisplayer : SingletonNetworkBehaviour<PlayerNameDisplayer>
{
    //[SerializeField]
    //private TextMeshPro _text;
    [SerializeField]
    private TMP_Text _nametext;

    LoginMenuController _loginMenuController;

    public override void OnStartClient()
    {
        base.OnStartClient();
        //SetName();
        PlayerNameTracker.OnNameChange += PlayerNameTracker_OnNameChange;
        _loginMenuController = GameObject.FindObjectOfType<LoginMenuController>();
        if(_loginMenuController) _loginMenuController.OnNameChanged += CallSetName;

    }
    private void Update()
    {
        if (IsOwner)
        {
            if (Input.GetKeyUp(KeyCode.Z))
            {
                PlayerNameTracker.SetName("Name", base.Owner);
            }
        }
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        PlayerNameTracker.OnNameChange -= PlayerNameTracker_OnNameChange;
    }

    public override void OnOwnershipClient(NetworkConnection prevOwner)
    {
        base.OnOwnershipClient(prevOwner);
        SetName();
    }


    private void PlayerNameTracker_OnNameChange(NetworkConnection arg1, string arg2)
    {
        if (arg1 != base.Owner)
            return;

        SetName();
    }


    /// <summary>
    /// Sets Text to the name for this objects owner.
    /// </summary>
    private void SetName()
    {

        string result = null;
        //Owner does nto exist.
        if (base.Owner.IsValid)
        {
            Debug.Log("player valid Name");
            result = PlayerNameTracker.GetPlayerName(base.Owner);
        }

        if (string.IsNullOrEmpty(result))
        {
            Debug.Log("player empty Name set it Default");
            result = "Player " + base.OwnerId;
        }

        // _text.text = result;
        if (_nametext != null)
        {
            Debug.Log("player final Name is :" + base.Owner + "::" + result);
            _nametext.text = result;
        }
        else
        {
            Debug.Log("player final Name is :"+base.Owner+"::" + result);
            GameObject.Find("NameText").GetComponent<Text>().text = result;
        }
    }

    public void CallSetName(string value)
    {
        if (IsOwner)
        {
            PlayerNameTracker.SetName(value, base.Owner);
        }
        
    }
}
