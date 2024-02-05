using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FishNet.Managing;
using FishNet.Component.Spawning;
using FishNet.Object;
using System;
using FishNet.CustomFishNet;
using FishNet.Transporting;

public class PlayerButton : Singleton<PlayerButton>
{

    public List<PlayerInfoClass> playerList = new List<PlayerInfoClass>();

    public List<Button> plyerBtnList = new List<Button>();

    [SerializeField]
    List<PlayerScript> players = new List<PlayerScript>();

    //[SerializeField]
    //List<Camera> _cameras = new List<Camera>();

    void Start()
    {
        foreach(Button btn in plyerBtnList)
        {
            btn.interactable = false;
        }

       

        ServerBroadCasting.Instance.onUpdatePlayerList += AbleButton;
       
    }

    void TestFunction()
    {
        Debug.LogError("Syukran");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
        }
    }

    public void OnCallPlayerListRequest()
    {
        ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
    }

    public void AbleButton(List<PlayerInfoClass> _playerList)
    {
        playerList = _playerList;
        players = GameObject.FindObjectsOfType<PlayerScript>().ToList();

        //_cameras = GameObject.FindObjectsOfType<Camera>().ToList();
        for (int i = 0; i < playerList.Count; i++)
        {
            //plyerBtnList[i].onClick.AddListener(() => OnMyButtonClick(_playerList[i].playerID));
            //plyerBtnList[i].onClick.AddListener(TestFunction);
            if (playerList[i].playerType == PlayerType.player)
            {
                if (playerList[i].playerID != -1)
                {
                    //Debug.Log("Index:" + i + " Active");
                    plyerBtnList[i].interactable = true;
                    foreach (PlayerScript player in players)
                    {
                        if (playerList[i].playerID == player.GetPlayerID())
                        {
                            player.SetPlayerInfo(playerList[i]);
                        }
                    }
                }
                else
                {
                    //Debug.Log("Index:" + i + " DeActive");
                    plyerBtnList[i].interactable = false;
                }
            }
            else if (playerList[i].playerType == PlayerType.empty)
            {
                plyerBtnList[i].interactable = false;
            }
        }
    }


    public GameObject parentObject;

    public string childObjectName = "Spectate";
  
    public void OnMyButtonClick(int curID)
    {
        Debug.LogError(curID);


        // Add your custom logic here based on the player ID

        Transform childTransform = parentObject.transform.Find(childObjectName);

        // Check if the child GameObject is found
        if (childTransform != null)
        {
            // Activate or perform actions on the child GameObject
            childTransform.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("Child GameObject not found!");
        }

        //for (int i = 0; i < playerList.Count; i++)
        //{
        //    if (playerList[i].playerID == curID)
        //    {
        //        playerList[i].thirdPeronCamera
        //    }
        //    else
        //    {
        //        plyerBtnList[i].interactable = false;
        //    }
        //}
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].NetworkObject.OwnerId == curID)
            {
                players[i].thirdPeronCamera.enabled = true;
                Debug.Log("No id : " + players[i].myPlayerInfoClass.playerID);
            }
            else
            {
                players[i].thirdPeronCamera.enabled = false;
            }
        }
    }
}
