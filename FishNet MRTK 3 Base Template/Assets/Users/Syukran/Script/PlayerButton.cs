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

    void Start()
    {
        foreach(Button btn in plyerBtnList)
        {
            btn.interactable = false;
        }

        ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();

        ServerBroadCasting.Instance.onUpdatePlayerList += AbleButton;

        //foreach (Button btn in plyerBtnList)
        //{
        //    btn.interactable = true;
        //    btn.onClick.AddListener(TestFunction);
        //}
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

    public void AbleButton(List<PlayerInfoClass> _playerList)
    {
        playerList = _playerList;
        players = GameObject.FindObjectsOfType<PlayerScript>().ToList();
        for (int i = 0; i < playerList.Count; i++)
        {
            //plyerBtnList[i].onClick.AddListener(() => OnMyButtonClick(_playerList[i].playerID));
            //plyerBtnList[i].onClick.AddListener(TestFunction);
            if (playerList[i].playerID != -1)
            {
                plyerBtnList[i].interactable = true;
            }
            else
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
    }
}
