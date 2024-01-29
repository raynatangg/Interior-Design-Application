using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class ExampleButton : NetworkBehaviour
{
    /// <summary>
    /// Only works with the Example Button Prefab
    /// Duplicate and edit to your required needs
    /// <summary>

    [Header("Example Object References")]
    public GameObject exampleText;

    //SyncVars are synced across the session and must be updated in Server for it to sync!
    [SyncVar(OnChange = nameof(OnValueChanged))] 
    public bool exampleTextActive = false;

    /// <summary>
    /// Called from the Example Button OnClick() Event
    /// </summary>
    public void OnClick()
    {
        ButtonOnClick_Server();
    }

    /// <summary>
    /// Called from client to server to update the SyncVar across all clients
    /// </summary>
    [ServerRpc(RequireOwnership = false)]
    public void ButtonOnClick_Server()
    {
        //Updates the SyncVar
        exampleTextActive = true;
    }

    /// <summary>
    /// Callback locally from the SyncVar being updated
    /// Perform your local actions here
    /// </summary>
    public void OnValueChanged(bool prev, bool next, bool asServer)
    {
        if (!asServer)
        {
            exampleText.SetActive(exampleTextActive);
        }
    }
}