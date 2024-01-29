//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.UI;
//using TMPro;
//using FishNet.Object;
//using FishNet.Object.Synchronizing;
//using FishNet;
//using FishNet.Connection;

//public class ExampleSlider : NetworkBehaviour
//{
//    /// <summary>
//    /// Only works with the Example Slider Prefab
//    /// Duplicate and edit to your required needs
//    /// <summary>

//    [Header("Example Object References")]
//    public PinchSlider exampleSliderObject;
//    public TextMeshPro exampleSliderValueText;
//    private bool isDragging = false;

//    [SyncVar(OnChange = nameof(OnHotjoin))]
//    public float sliderValue = 0f;
//    private NetworkObject networkObject;

//    private void Awake()
//    {
//        //Subscribe to ExamplePinchSlider's Events
//        exampleSliderObject.OnValueUpdated.AddListener((med) => this.OnValueUpdated());
//        exampleSliderObject.OnInteractionStarted.AddListener((med) => this.OnInteractionStarted());
//        exampleSliderObject.OnInteractionEnded.AddListener((med) => this.OnInteractionEnded());

//        //Reference this component's Network Object
//        networkObject = this.GetComponent<NetworkObject>();
//    }

//    /// <summary>
//    /// Called from the Example Slider OnValueUpdated() Event
//    /// </summary>
//    public void OnValueUpdated()
//    {
//        if (isDragging)
//        {
//            //Update value text locally
//            exampleSliderValueText.text = exampleSliderObject.SliderValue.ToString("0.00");

//            //Update slider value across network
//            OnValueUpdated_Server(exampleSliderObject.SliderValue);
//        }
//    }

//    /// <summary>
//    /// Called from client to server to update the slider's value across all clients
//    /// </summary>
//    [ServerRpc(RequireOwnership = false)]
//    public void OnValueUpdated_Server(float val)
//    {
//        OnValueUpdated_Observer(val);
//    }

//    /// <summary>
//    /// Clients receive slider value and updates locally
//    /// </summary>
//    [ObserversRpc(IncludeOwner = false)]
//    public void OnValueUpdated_Observer(float val)
//    {
//        exampleSliderObject.SliderValue = val;
//        exampleSliderValueText.text = exampleSliderObject.SliderValue.ToString("0.00");
//    }

//    /// <summary>
//    /// On hotjoin
//    /// </summary>
//    public void OnHotjoin(float prev, float next, bool asServer)
//    {
//        if (!asServer)
//        {
//            exampleSliderObject.SliderValue = next;
//            exampleSliderValueText.text = exampleSliderObject.SliderValue.ToString("0.00");
//        }
//    }

//    /// <summary>
//    /// Called from client to server to update the SyncVar
//    /// </summary>
//    [ServerRpc(RequireOwnership = false)]
//    public void OnValueLastUpdate_Server(float val)
//    {
//        sliderValue = exampleSliderObject.SliderValue;
//    }

//    #region Ownership Handlers
//    private void OnApplicationQuit()
//    {
//        if (networkObject.IsOwner)
//            ServerRemoveOwnership(networkObject);
//    }

//    public void OnInteractionEnded()
//    {
//        OnValueLastUpdate_Server(exampleSliderObject.SliderValue);

//        ServerRemoveOwnership(networkObject);
//        isDragging = false;
//    }
    
//    public void OnInteractionStarted()
//    {
//        ServerRequestOwnership(networkObject, InstanceFinder.NetworkManager.ClientManager.Connection);
//        isDragging = true;
//    }

//    [ServerRpc(RequireOwnership = false)]
//    private void ServerRequestOwnership(NetworkObject nob, NetworkConnection netCon)
//    {
//        nob.GiveOwnership(netCon);
//    }

//    [ServerRpc]
//    private void ServerRemoveOwnership(NetworkObject nob)
//    {
//        nob.RemoveOwnership();
//    }
//    #endregion
//}