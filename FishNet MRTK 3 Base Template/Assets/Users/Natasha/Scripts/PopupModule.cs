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
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;
                
                case DisconnectReason.Timeout:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.HostUnreachable:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.NetworkUnreachable:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.RemoteConnectionClose:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.DisconnectPeerCalled:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.ConnectionRejected:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.InvalidProtocol:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;

                case DisconnectReason.UnknownHost:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;
                
                case DisconnectReason.Reconnect:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;
                
                case DisconnectReason.PeerToPeerConnection:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;
                
                case DisconnectReason.PeerNotFound:
                    _textMeshPro.SetText(disconnectInfo.Reason.ToString());
                    break;
            }
            _popupPanel.SetActive(true);
        }

        
    }
}
