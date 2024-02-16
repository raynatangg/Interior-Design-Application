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

    private OneCameraOnly oneCamera;
    private CameraSpectateMode cameraSpectate;
    public checkDevice cd;

    public Transform ModelInitPos;

    public int isChecking = 0;
    public int currentPlayerView = -1;

    public GameObject SpectatorClientLogin;

    //[SerializeField]
    //List<Camera> _cameras = new List<Camera>();

    void Start()
    {
        foreach(Button btn in plyerBtnList)
        {
            btn.interactable = false;
        }


        ServerBroadCasting.Instance.onUpdatePlayerList += AbleButton;
        //ServerBroadCasting.Instance.onUpdatePlayerList += CheckButtonPlayerList;

        StartCoroutine(SpectateJoin());

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
            //EmptyCheckButton();

        }
    }

    public void RefreshPlayerList() 
    {
        ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
    }



    IEnumerator SpectateJoin()
    {
        while (isChecking == 0)
        {
            yield return new WaitForSeconds(0.5f);
            SpectatorClientLogin.SetActive(true);
        }
    }

    public void OnCallPlayerListRequest()
    {
        ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
    }

    public void AbleButton(List<PlayerInfoClass> _playerList)
    {
        //int isNull = 0;
        //foreach (PlayerInfoClass player in _playerList)
        //{
        //    Debug.LogError(player.playerID);
        //}
        CloseAllBtns();
        playerList = _playerList;
        players = GameObject.FindObjectsOfType<PlayerScript>().ToList();
        bool hvPlayer = false;
        playerList.ForEach(x => {
            if(x.playerType == PlayerType.player)
            {
                hvPlayer = true;
            }
        });

        if (hvPlayer)
        {
            //_cameras = GameObject.FindObjectsOfType<Camera>().ToList();
            for (int i = 0; i < playerList.Count; i++)
            {

                //plyerBtnList[i].onClick.AddListener(TestFunction);
                if (playerList[i].playerType == PlayerType.player)
                {
                    if (playerList[i].playerID != -1)
                    {
                        //Debug.Log("Index:" + i + " Active");
                        plyerBtnList[i].interactable = true;
                        //plyerBtnList[i].onClick.AddListener(() => OnMyButtonClick(_playerList[i].playerPos));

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
                        //unable the button interactable
                        plyerBtnList[i].interactable = false;
                    }
                }
                else if (playerList[i].playerType == PlayerType.coach)
                {
                    Debug.LogError("Coach Player");
                    plyerBtnList[i].interactable = false;
                    //CoachIn = 1;

                }
                //else if (playerList[i].playerType == PlayerType.empty)
                //{
                //    Debug.LogError("Empty Player");
                //    plyerBtnList[i].interactable = false;

                //}
            }
            //cd.UnEmptyButtonCamera();
            OnGodViewResetChecking();
        }
        else
        {
            //Debug.Log("Brandon Pasti!");
            cd.EmptyButtonCamera();
        }

    }

    private void CloseAllBtns()
    {
        foreach(Button btn in plyerBtnList)
        {
            btn.interactable = false;
        }
    }

    public void OnGodViewResetChecking()
    {
        if (currentPlayerView != -1)
        {
            playerList.ForEach(x =>
            {
                //if (currentPlayerView == x.playerPos)
                //{
                    if (x.playerID == -1)
                    {
                        // reset to god view
                        cd.EmptyButtonCamera();

                        //foreach (Button btn in plyerBtnList)
                        //{
                        //    btn.interactable = false;
                        //}

                    //for(int i = 0; i < plyerBtnList.Count; i++)
                    //{
                    //    plyerBtnList[i].interactable = false;
                    //}
                    }
                //}
            });
        }
    }


    public GameObject parentObject;

    public string childObjectName = "Spectate";



    public void OnMyButtonClick(int pos)
    {
        currentPlayerView = pos;
        //// Add your custom logic here based on the player

        Transform childTransform = parentObject.transform.Find("Generic Male Avatar").transform.Find(childObjectName);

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

        players.ForEach(x =>
        {
            if (x.GetPlayerInfo().playerPos == pos)
            {
                x.thirdPeronCamera.enabled = true;
            }
            else
            {
                x.thirdPeronCamera.enabled = false;
            }
        });


        //for (int i = 0; i < players.Count; i++)
        //{
        //    if (players[i].NetworkObject.OwnerId == curID)
        //    {
        //        players[i].thirdPeronCamera.enabled = true;
        //        Debug.Log("No id : " + players[i].myPlayerInfoClass.playerID);
        //    }
        //    else
        //    {
        //        players[i].thirdPeronCamera.enabled = false;
        //    }
        //}

        //ServerBroadCasting.Instance.onUpdatePlayerList += CheckButtonPlayerList;

    }
}
