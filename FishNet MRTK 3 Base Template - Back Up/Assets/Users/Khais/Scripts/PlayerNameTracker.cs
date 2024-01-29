using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerNameTracker : SingletonNetworkBehaviour<PlayerNameTracker>
{
    /// <summary>
    /// Called when any player changes their name.
    /// </summary>
    public static event Action<NetworkConnection, string> OnNameChange;

    /// <summary>
    /// Collection of each player name for connections.
    /// </summary>
    [SyncObject]
    private readonly SyncDictionary<NetworkConnection, string> _playerNames = new SyncDictionary<NetworkConnection, string>();

    /// <summary>
    /// Singleton instance of this object.
    /// </summary>
    private static PlayerNameTracker _instance;

    private int NameCounter;
    private string oriName = "";
    private int counter = 0;
    private void Awake()
    {
        _instance = this;
        _playerNames.OnChange += _playerNames_OnChange;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        base.NetworkManager.ServerManager.OnRemoteConnectionState += ServerManager_OnRemoteConnectionState;
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        base.NetworkManager.ServerManager.OnRemoteConnectionState -= ServerManager_OnRemoteConnectionState;
    }

    /// <summary>
    /// Called when a remote client connection state changes.
    /// </summary>
    private void ServerManager_OnRemoteConnectionState(NetworkConnection arg1, FishNet.Transporting.RemoteConnectionStateArgs arg2)
    {
        if (arg2.ConnectionState != RemoteConnectionState.Started)
            _playerNames.Remove(arg1);
    }

    /// <summary>
    /// Optional callback when the playerNames collection changes.
    /// </summary>
    private void _playerNames_OnChange(SyncDictionaryOperation op, NetworkConnection key, string value, bool asServer)
    {
        if (op == SyncDictionaryOperation.Add || op == SyncDictionaryOperation.Set)
            OnNameChange?.Invoke(key, value);
    }

    /// <summary> 
    /// Gets a player name. Works on server or client.
    /// </summary>
    public static string GetPlayerName(NetworkConnection conn)
    {
        if (_instance._playerNames.TryGetValue(conn, out string result))
            return result;
        else
            return string.Empty;
    }

    /// <summary>
    /// Lets clients set their name.
    /// </summary>

    [Client]
    public static void SetName(string name,NetworkConnection sender)
    {
        Debug.Log("client start call set name: " + name);
        _instance.ServerSetName(name,sender);
    }

    /// <summary>
    /// Sets name on server.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="sender"></param>
    [ServerRpc(RequireOwnership = false)]
    private void ServerSetName(string name, NetworkConnection sender)
    {
        Debug.Log("Check name list 1 " + name);
        if (_playerNames.Count == 0)
        {
            Debug.Log("Check name list 2 " + sender.ClientId + "," + name);
            NameCounter++;
            _instance._playerNames[sender] = name;
        }
        else
        {
            Debug.Log("Check name list 3 " + sender.ClientId + " ," + name);
            NameCounter++;
            oriName = name;
            _instance._playerNames[sender] = SearchSameName(name);
        }

    }
   
    private string SearchSameName(string cname)
    {
        Debug.Log("Search name list 1 " + cname) ;
        KeyValuePair<NetworkConnection, string> searchResult = _playerNames.FirstOrDefault(s => s.Value == cname);
        if(searchResult.Value == null)
        {
            counter = 0;
            Debug.Log("Search name list 2 " + searchResult.Value + " , "+searchResult.Key);
            Debug.Log("Search name list 2 " + cname);
            return cname;
        }
        else
        {
            Debug.Log("Search name list 3" + searchResult.Value + " " + searchResult.Key);
            counter++;
            string tmpName = cname;
            string chgName = oriName + " " + counter.ToString();
            cname = chgName;
            chgName = tmpName;
            Debug.Log("Search name list 4" + cname);
            return SearchSameName(cname);
        }

       // return name;
       
    }
}
