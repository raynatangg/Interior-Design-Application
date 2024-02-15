using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class test : MonoBehaviour
{

    // Start is called before the first frame update
    public List<PlayerInfoClass> playerList = new List<PlayerInfoClass>();
    void Start()
    {

        ServerBroadCasting.Instance.onUpdatePlayerList += Myfunction;
    }

    private void Myfunction(List<PlayerInfoClass> _playerList)
    {
        playerList = _playerList;

        List<PlayerScript> playerScripts = new List<PlayerScript>();
        playerScripts = GameObject.FindObjectsOfType<PlayerScript>().ToList();

        foreach (PlayerScript p in playerScripts)
        {
            PlayerInfoClass playerInfo = playerList.Find(x => x.playerID == p.GetPlayerID());
            if (playerInfo != null)
                p.myPlayerInfoClass = playerInfo;
        }
    }

}
