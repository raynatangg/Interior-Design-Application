
using FishNet;

public class APIConnection : SingletonNetworkBehaviour<APIConnection>
{
    public void OnLogin(string IPAddress, string Port = "3000", string playerName = "Player")
    {
        ushort port;
        port = ushort.Parse(Port);
        InstanceFinder.ClientManager.StartConnection(IPAddress);
        // PlayerNameTracker.SetName(playerName);
    }
}
