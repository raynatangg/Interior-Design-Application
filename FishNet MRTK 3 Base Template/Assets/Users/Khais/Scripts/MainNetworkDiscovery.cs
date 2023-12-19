using FishNet.Managing;
using FishNet.Managing.Logging;
using FishNet.Transporting;
using FishNet.Discovery;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using FishNet;
using FishNet.Authenticating;
using FishNet.Connection;
using FishNet.Managing.Server;
using GameKit.Utilities;

public class MainNetworkDiscovery : Singleton<MainNetworkDiscovery>
{
    public bool isServer;
    [SerializeField]
    public NetworkDiscovery networkDiscovery;

    private Vector2 _serversListScrollVector;
    private readonly List<IPEndPoint> _endPoints = new List<IPEndPoint>();

    public List<string> NameList = new List<string>();

    private void Start()
    {
        if (networkDiscovery == null) networkDiscovery = FindObjectOfType<NetworkDiscovery>();

        networkDiscovery.ServerFoundCallback += endPoint =>
        {
            if (!_endPoints.Contains(endPoint)) _endPoints.Add(endPoint);
        };

        InstanceFinder.ServerManager.OnServerConnectionState += ServerConnectionStateChangedHandler;
        if (isServer)
        {
            StartServer();
        }
        else
        {
            //InstanceFinder.ClientManager.StartConnection("192.168.23.1");
            // APIConnection.Instance.OnLogin("192.168.10.16");
            APIConnection.Instance.OnLogin("192.168.10.36");
        }
    }
    private void OnGUI()
    {
        GUILayoutOption buttonHeight = GUILayout.Height(30.0f);

        using (new GUILayout.AreaScope(new Rect(Screen.width - 240.0f - 10.0f, 10.0f, 240.0f, Screen.height - 20.0f)))
        {
            GUILayout.Box("Searching");

            using (new GUILayout.HorizontalScope())
            {
                if (networkDiscovery.IsSearching)
                {
                    if (GUILayout.Button("Stop", buttonHeight)) networkDiscovery.StopSearchingOrAdvertising();
                }
                else
                {
                    if (GUILayout.Button("Start", buttonHeight)) networkDiscovery.SearchForServers();
                }
            }

            if (_endPoints.Count < 1) return;

            GUILayout.Box("Servers");

            _serversListScrollVector = GUILayout.BeginScrollView(_serversListScrollVector);

            foreach (IPEndPoint endPoint in _endPoints)
            {
                string ipAddress = endPoint.Address.ToString();
                if (!GUILayout.Button(ipAddress)) continue;

                networkDiscovery.StopSearchingOrAdvertising();

                InstanceFinder.ClientManager.StartConnection(ipAddress);
            }

            GUILayout.EndScrollView();
        }
    }

    private void ServerConnectionStateChangedHandler(ServerConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Started)
        {
            //Server joins its own session as client
            // InstanceFinder.ClientManager.StartConnection();

            StartAdvertisingServer();
        }
        else if (args.ConnectionState == LocalConnectionState.Stopping)
        {
            StopAdvertisingServer();
        }
    }

    private void StartServer()
    {
        InstanceFinder.ServerManager.StartConnection();
    }

    private void StopServer()
    {
        InstanceFinder.ServerManager.StopConnection(true);
    }

    private void OnApplicationQuit()
    {
        StopServer();
    }

    private void StartAdvertisingServer()
    {
        if (!networkDiscovery.IsAdvertising)
        {
            networkDiscovery.AdvertiseServer();
           
             
                //InstanceFinder.ClientManager.StartConnection("192.168.23.1");
        }
    }

    private void StopAdvertisingServer()
    {
        if (networkDiscovery.IsAdvertising)
        {
            networkDiscovery.StopSearchingOrAdvertising();
        }
    }
}

