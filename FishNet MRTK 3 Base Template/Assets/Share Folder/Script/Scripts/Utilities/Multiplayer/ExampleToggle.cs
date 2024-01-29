//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.UI;
//using FishNet.Object;
//using FishNet.Object.Synchronizing;

//public class ExampleToggle : NetworkBehaviour
//{
//    /// <summary>
//    /// Only works with the Example Toggle Prefab
//    /// Duplicate and edit to your required needs
//    /// <summary>

//    [Header("Example Object References")]
//    public Interactable exampleToggleObject;

//    //SyncVars are synced across the session and must be updated in Server for it to sync!
//    [SyncVar(OnChange = nameof(OnHotJoin))]
//    public bool toggleState = false;

//    private void Awake()
//    {
//        toggleState = exampleToggleObject.IsToggled;
//    }

//    /// <summary>
//    /// Called from the Example Toggle OnClick() Event
//    /// </summary>
//    public void OnClick()
//    {
//        ToggleOnClick_Server(exampleToggleObject.IsToggled);
//    }

//    /// <summary>
//    /// Called from client to server to update the SyncVar across all clients
//    /// </summary>
//    [ServerRpc(RequireOwnership = false)]
//    public void ToggleOnClick_Server(bool isToggled)
//    {
//        //Updates the SyncVar
//        toggleState = isToggled;
//    }

//    /// <summary>
//    /// Callback locally from the SyncVar being updated
//    /// Perform your local actions here
//    /// </summary>
//    public void OnHotJoin(bool prev, bool next, bool asServer)
//    {
//        if (!asServer)
//        {
//            exampleToggleObject.IsToggled = toggleState;
//        }
//    }
//}