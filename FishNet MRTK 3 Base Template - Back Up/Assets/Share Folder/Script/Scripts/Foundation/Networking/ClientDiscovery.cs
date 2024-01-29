//using FishNet;
//using FishNet.Managing;
//using FishNet.Managing.Logging;
//using FishNet.Transporting;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Net.NetworkInformation;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using UnityEngine;

//public class ClientDiscovery : MonoBehaviour
//{
//    private void Awake()
//    {
//#if UNITY_EDITOR
//        InstanceFinder.TransportManager.Transport.SetClientAddress("localhost");
//        InstanceFinder.TransportManager.Transport.SetServerBindAddress("", IPAddressType.IPv4);
//#endif
//    }

//    private void Start()
//	{
//		InstanceFinder.ClientManager.OnClientConnectionState += ClientConnectionStateChangedHandler;
//	}

//	private void ClientConnectionStateChangedHandler(ClientConnectionStateArgs args)
//	{
//		if (args.ConnectionState == LocalConnectionState.Starting)
//		{

//		}
//		else if (args.ConnectionState == LocalConnectionState.Started)
//		{
//			ProjectSettingsManager.Instance.StartExperience();
//		}
//		else if (args.ConnectionState == LocalConnectionState.Stopped)
//		{

//		}
//	}

//	public void ConnectToStaticServer()
//    {
//		InstanceFinder.ClientManager.StartConnection();
//		Debug.Log("Attempting to connect to " + InstanceFinder.TransportManager.Transport.GetClientAddress() + " at port " + InstanceFinder.TransportManager.Transport.GetPort());
//	}

//	#region On ApplicationEnd unsubscribe handlers
//	private void OnDisable()
//	{
//		InstanceFinder.ClientManager.OnClientConnectionState -= ClientConnectionStateChangedHandler;
//	}

//	private void OnDestroy()
//	{
//		InstanceFinder.ClientManager.OnClientConnectionState -= ClientConnectionStateChangedHandler;
//	}

//	private void OnApplicationQuit()
//	{
//		InstanceFinder.ClientManager.OnClientConnectionState -= ClientConnectionStateChangedHandler;
//	}
//	#endregion

//	[System.Serializable]
//	public class ServerList
//	{
//		public string ipAddress;
//		public bool isFound;
//	}
//}