using LiteNetLib;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FishNet.CustomFishNet
{
    public class FishnetInfoGetter : MonoBehaviour
    {

        public static FishnetInfoGetter Instance;

        public delegate void OnDisconnected(NetPeer peer, DisconnectInfo disconnectInfo);
        public OnDisconnected onDisconnected;
        private void OnEnable()
        {
            Instance = this;
            //onDisconnected += DisconnectEvent;// Register the function
        }
        private void OnDisable()
        {
            //onDisconnected -= DisconnectEvent;// UnRegister the function
        }

        public void DisconnectEvent(NetPeer peer, DisconnectInfo disconnectInfo)// The function to register
        {
            if (disconnectInfo.Reason == DisconnectReason.ConnectionRejected) // Use DisconnectReason to check is which reason, is Enum
            {
                Debug.Log($"My Local client disconnect reason: {disconnectInfo.Reason}.");
            }
        }

    }
}
