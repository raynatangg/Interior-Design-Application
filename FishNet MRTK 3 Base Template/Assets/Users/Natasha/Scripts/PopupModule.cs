using FishNet.CustomFishNet;
using LiteNetLib;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Microsoft.MixedReality.GraphicsTools.MeshInstancer;

namespace SEEL.InteriorDesign
{
    public class PopupModule : MonoBehaviour
    {       
        [SerializeField] private TextMeshProUGUI _textMeshPro;
        [SerializeField] private GameObject _popupPanel;

        private void OnEnable()
        {
            FishnetInfoGetter.Instance.onDisconnected += DisconnectEvent;            
        }

        private void OnDisable()
        {
            FishnetInfoGetter.Instance.onDisconnected -= DisconnectEvent;
        }

        private void DisconnectEvent(NetPeer peer, DisconnectInfo disconnectInfo)
        {            
            //Debug.LogWarning($"[PopupModule]: {disconnectInfo.Reason}");

            switch (disconnectInfo.Reason)
            {
                case DisconnectReason.ConnectionFailed:
                    _textMeshPro.SetText("Oops! Connection Failed. Check your internet connection and try again");
                    break;
                
                case DisconnectReason.Timeout:
                    _textMeshPro.SetText("Uh-oh!Time out");
                    break;

                case DisconnectReason.HostUnreachable:
                    _textMeshPro.SetText("Host Unreachable. Double check the host address and ensure your internet connection is stable");
                    break;

                case DisconnectReason.NetworkUnreachable:
                    _textMeshPro.SetText("Network Unreachable. We hit a roadblock in reaching the network. Verify your internet connection and try again");
                    break;

                case DisconnectReason.RemoteConnectionClose:
                    _textMeshPro.SetText(")h no! The remote connection has been unexpectedly closed.");
                    break;

                case DisconnectReason.DisconnectPeerCalled:
                    _textMeshPro.SetText("It seems the connection was intentionally terminated. Try reconnecting.");
                    break;

                case DisconnectReason.ConnectionRejected:
                    _textMeshPro.SetText("Oops! Your connection request didn't make it through. Double check your credentials or try again later");
                    break;

                case DisconnectReason.InvalidProtocol:
                    _textMeshPro.SetText("Whoops! It looks like the protocal used is invalid. Ensure the correct protocol is selected.");
                    break;

                case DisconnectReason.UnknownHost:
                    _textMeshPro.SetText("Unknown Host. Double check the host address and make sure it's correct");
                    break;
                
                case DisconnectReason.Reconnect:
                    _textMeshPro.SetText("Sorry, we are having trouble reconnecting. Please try again");
                    break;
                
                case DisconnectReason.PeerToPeerConnection:
                    _textMeshPro.SetText("Uh-oh! Peer to peer connection");
                    break;
                
                case DisconnectReason.PeerNotFound:
                    _textMeshPro.SetText("Oops! We couldn't locate the intended peer for this connection.");
                    break;
            }
            _popupPanel.SetActive(true);
        }

        
    }
}
