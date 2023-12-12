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
using FishNet.Object;

public class APIConnection : SingletonNetworkBehaviour<APIConnection>
{
    public void OnLogin(string IPAddress, string Port = "3000", string playerName = "Player")
    {
        ushort port;
        port = ushort.Parse(Port);
        InstanceFinder.ClientManager.StartConnection(IPAddress, MainNetworkDiscovery.Instance.networkDiscovery.port);
        PlayerNameTracker.Instance.SetName(playerName);
    }
}
