using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Component.Spawning;
using FishNet.Object;
using FishNet.Connection;
using FishNet.Transporting;
using FishNet.Managing;
using Unity.VisualScripting;
using FishNet.CustomFishNet;

public class PlayerInfoGetSet : Singleton<PlayerInfoGetSet>
{
    public List<PlayerInfoClass> playerList = new List<PlayerInfoClass>();
    public List<PlayerInfoClass> coachList = new List<PlayerInfoClass>();

    [SerializeField] PlayerSpawner playerSpawner;
    [SerializeField] NetworkManager networkManager;

    private void Start() {
        ServerBroadCasting.Instance.onReceiveDefaultData += DefineListLength;

        playerSpawner.OnSpawned += UpdatePlayerList;

        // networkManager.TransportManager.Transport.OnRemoteConnectionState += WhenPlayerDisconnected;
        FishnetInfoGetter.Instance.onConnected += WhenPlayerDisconnected;
    }

    private void UpdatePlayerList(NetworkObject obj) {
        PlayerScript playerScript = obj.GetComponent<PlayerScript>();
#if UNITY_WEBGL
        foreach (PlayerInfoClass player in coachList)
        {
            if (player.playerType == PlayerType.empty)
            {
                player.playerID = obj.OwnerId;
                player.playerType = PlayerType.coach;
                playerScript.SetPlayerInfo(player);
                //ServerBroadCasting.Instance.ServerBroadCastPlayerList(coachList);
                break;
            }
        }
#elif UNITY_EDITOR || UNITY_WSA || UNITY_STANDALONE_WIN
        foreach (PlayerInfoClass player in playerList) {
            if(player.playerType == PlayerType.empty) {
                player.playerID = obj.OwnerId;
                player.playerType = PlayerType.player;
                playerScript.SetPlayerInfo(player);
                ServerBroadCasting.Instance.ServerBroadCastPlayerList(playerList);
                break;
            }
        }
#endif
    }

    private void DefineListLength() {
        for(int i = 0; i < ServerBroadCasting.Instance.DefaultServerDataSetting.playerJoinLimit; i++) {
            playerList.Add(new PlayerInfoClass() {
                playerID = -1,
                playerType = PlayerType.empty,
                playerPos = i
            });
        }

        for (int i = 0; i < ServerBroadCasting.Instance.DefaultServerDataSetting.coachJoinLimit; i++)
        {
            coachList.Add(new PlayerInfoClass()
            {
                playerID = -1,
                playerType = PlayerType.empty,
                playerPos = i
            });
        }
    }

    private void WhenPlayerDisconnected(RemoteConnectionStateArgs args) {
        if (args.ConnectionState == RemoteConnectionState.Stopped) {
            PlayerInfoClass playerInfo = playerList.Find(x => x.playerID == args.ConnectionId);
            if (playerInfo != null) 
            {
                playerInfo.playerID = -1;
                playerInfo.playerType = PlayerType.empty;
                ServerBroadCasting.Instance.ServerBroadCastPlayerList(playerList);
            }

            PlayerInfoClass coachInfo = coachList.Find(x => x.playerID == args.ConnectionId);
            if (coachInfo != null)
            {
                coachInfo.playerID = -1;
                coachInfo.playerType = PlayerType.empty;
                //ServerBroadCasting.Instance.ServerBroadCastPlayerList(coachList);
            }
        }


    }
}
