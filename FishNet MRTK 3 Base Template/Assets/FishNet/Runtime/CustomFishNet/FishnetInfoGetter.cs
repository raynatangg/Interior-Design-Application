using LiteNetLib;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Managing.Server;
using FishNet.Transporting;

namespace FishNet.CustomFishNet
{
    public class FishnetInfoGetter : MonoBehaviour
    {

        public static FishnetInfoGetter Instance;

        public delegate void OnDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);
        public OnDisconnected onDisconnected;

        public delegate void OnConnected(RemoteConnectionStateArgs arg);
        public OnConnected onConnected;

        private void OnEnable()
        {
            //OnRemoteConnectionState
            Instance = this;
            //onDisconnected += DisconnectEvent;// Register the function
           // onConnected += ConnectEvent;
        }

        //private void ConnectEvent(NetPeer peer)
        //{
        //    //Debug.LogWarning($"[PopupModule]: {disconnectInfo.Reason}");
        //    switch (peer.ConnectionState) { 
        //        case ConnectionState.Connected:
        //            Debug.Log("Player " + peer.Id + " is Connected");
        //            break;
        //        case ConnectionState.Disconnected:
        //            Debug.Log("Player " + peer.Id + " is DisConnected");
        //            break;
        //    }
           
        //}

    }
}
