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
using UnityEditor.PackageManager;

public class MainNetworkDiscovery : Singleton<MainNetworkDiscovery>
{

    [SerializeField]
    public NetworkDiscovery networkDiscovery;

    public List<string> NameList = new List<string>();

    private void Start()
    {
        if (networkDiscovery == null) networkDiscovery = FindObjectOfType<NetworkDiscovery>();

        InstanceFinder.ServerManager.OnServerConnectionState += ServerConnectionStateChangedHandler;
        StartServer();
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

