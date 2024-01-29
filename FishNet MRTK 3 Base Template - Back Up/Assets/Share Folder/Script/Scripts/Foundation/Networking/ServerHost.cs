//using FishNet;
//using FishNet.Managing;
//using FishNet.Managing.Logging;
//using FishNet.Transporting;
//using System;
//using System.Linq;
//using System.Net.NetworkInformation;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;
//using UnityEngine;

//public class ServerHost : MonoBehaviour
//{
//	[Tooltip("A string that differentiates your application/game from others. Must not be null, empty, or blank.")]
//	public string secret;

//	[Tooltip("The maximum amount of ports allowed to utilize. Higher value means more ports to search through for client network discovery!")]
//	public int portRange;

//	private UdpClient _serverUdpClient;

//	private void Awake()
//	{
//#if UNITY_EDITOR
//		InstanceFinder.TransportManager.Transport.SetClientAddress("localhost");
//		InstanceFinder.TransportManager.Transport.SetServerBindAddress("", IPAddressType.IPv4);
//#endif
//	}

//	public void Start()
//	{
//		InstanceFinder.ServerManager.OnServerConnectionState += ServerConnectionStateChangedHandler;

//		//Immediately starts a server on application start
//		InstanceFinder.TransportManager.Transport.SetPort(PortToUse(InstanceFinder.TransportManager.Transport.GetPort()));
//		InstanceFinder.ServerManager.StartConnection();
//	}

//	private void ServerConnectionStateChangedHandler(ServerConnectionStateArgs args)
//	{
//		if (args.ConnectionState == LocalConnectionState.Started)
//		{
//			//Server joins its own session as client
//			InstanceFinder.ClientManager.StartConnection();

//			ProjectSettingsManager.Instance.StartExperience();

//			StartAdvertisingServer();
//		}
//		else if (args.ConnectionState == LocalConnectionState.Stopping)
//		{
//			StopAdvertisingServer();
//		}
//	}

//	public void StartAdvertisingServer()
//	{
//		//Advertising Port is 100 more than Transport Port
//		int port = InstanceFinder.TransportManager.Transport.GetPort() + 100;

//		if (!InstanceFinder.IsServer)
//		{
//			if (NetworkManager.StaticCanLog(LoggingType.Warning)) Debug.LogWarning("Unable to start advertising server. Server is inactive.", this);

//			return;
//		}

//		if (_serverUdpClient != null)
//		{
//			if (NetworkManager.StaticCanLog(LoggingType.Common)) Debug.Log("Server is already being advertised.", this);

//			return;
//		}

//		if (port == InstanceFinder.TransportManager.Transport.GetPort())
//		{
//			if (NetworkManager.StaticCanLog(LoggingType.Warning)) Debug.LogWarning("Unable to start advertising server on the same port as the transport.", this);

//			return;
//		}

//		_serverUdpClient = new UdpClient(port)
//		{
//			EnableBroadcast = true,
//			MulticastLoopback = false,
//		};

//		Task.Run(AdvertiseServerAsync);

//		if (NetworkManager.StaticCanLog(LoggingType.Common)) Debug.Log("Started advertising server on port " + port + ", Transport port at " + InstanceFinder.TransportManager.Transport.GetPort(), this);
//	}

//	private async void AdvertiseServerAsync()
//	{
//		while (_serverUdpClient != null)
//		{
//			await Task.Delay(TimeSpan.FromSeconds(1f));

//			UdpReceiveResult result = await _serverUdpClient.ReceiveAsync();

//			string receivedSecret = Encoding.UTF8.GetString(result.Buffer);

//			if (receivedSecret == secret)
//			{
//				byte[] okBytes = BitConverter.GetBytes(true);

//				await _serverUdpClient.SendAsync(okBytes, okBytes.Length, result.RemoteEndPoint);
//			}
//		}
//	}

//	public void StopAdvertisingServer()
//	{
//		if (_serverUdpClient == null) return;

//		_serverUdpClient.Close();

//		_serverUdpClient = null;

//		if (NetworkManager.StaticCanLog(LoggingType.Common)) Debug.Log("Stopped advertising server.", this);
//	}

//	#region On ApplicationEnd unsubscribe handlers
//	private void OnDisable()
//	{
//		InstanceFinder.ServerManager.OnServerConnectionState -= ServerConnectionStateChangedHandler;
//	}

//	private void OnDestroy()
//	{
//		InstanceFinder.ServerManager.OnServerConnectionState -= ServerConnectionStateChangedHandler;
//	}

//	private void OnApplicationQuit()
//	{
//		InstanceFinder.ServerManager.OnServerConnectionState -= ServerConnectionStateChangedHandler;
//	}
//	#endregion

//	private ushort PortToUse(int _portToCheck)
//    {
//		///<summary>
//		///Checks the port to make sure it is open for application, if close probably means another instance is running and this instance should use the next available
//		/// </summary>
		
//		bool portInUse = false;
//		int portToCheck = _portToCheck;

//		//Checks the next (portRange) amount of ports for availability
//		for (int i = 0; i < portRange; i++)
//        {
//			portToCheck = _portToCheck++;

//			portInUse = IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners().Any(p => p.Port == portToCheck);

//			if (portInUse)
//			{
//				//Current checked port in use, try checking next port
//				Debug.LogFormat("Port {0} in use, checking the next port", portToCheck);
//			}
//			else
//			{
//				break;
//			}
//		}

//		return Convert.ToUInt16(portToCheck);
//	}
//}
