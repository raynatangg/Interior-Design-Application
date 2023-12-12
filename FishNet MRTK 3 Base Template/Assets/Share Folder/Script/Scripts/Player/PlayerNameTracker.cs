using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mesh;

public class PlayerNameTracker : SingletonNetworkBehaviour<PlayerNameTracker>
{
    public event Action<NetworkConnection, string> OnNameChange;

    [SerializeField]
    [SyncObject]
    public readonly SyncDictionary<NetworkConnection, string> _playerNames = new SyncDictionary<NetworkConnection, string>();

    private void Awake()
    {
        _playerNames.OnChange += _playerNames_OnChange;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        base.NetworkManager.ServerManager.OnRemoteConnectionState += ServerManager_OnRemoteConnectionState;
    }

    private void ServerManager_OnRemoteConnectionState(NetworkConnection arg1, FishNet.Transporting.RemoteConnectionStateArgs arg2)
    {
        if (arg2.ConnectionState != FishNet.Transporting.RemoteConnectionState.Started)
        {
            _playerNames.Remove(arg1);
            NameCounter--;
        }
    }

    private void _playerNames_OnChange(SyncDictionaryOperation op, NetworkConnection key, string value , bool asServer)
    {
        if (op == SyncDictionaryOperation.Add || op == SyncDictionaryOperation.Set)
            OnNameChange?.Invoke(key, value);
    }

    public string GetPlayerName(NetworkConnection conn)
    {
        if (_playerNames.TryGetValue(conn, out string result))
            return result;
        else
            return string.Empty;
    }

    [Client]
    public void SetName(string name)
    {
        ServerSetName(name);
    }

    private int NameCounter = 0;
    [ServerRpc(RequireOwnership = false)]
    void ServerSetName(string name, NetworkConnection sender = null)
    {
        KeyValuePair<NetworkConnection,string> searchResult = _playerNames.FirstOrDefault(s => s.Value == name);
        if (searchResult.Value != null&&searchResult.Key!=null)//if match
        {
            NameCounter++;
            name = name +" "+ NameCounter.ToString();
        }

        _playerNames[sender] = name;
    }
}
