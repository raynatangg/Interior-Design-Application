//using FishNet.Component.Transforming;
//using Microsoft.MixedReality.Toolkit.UI;
//using FishNet.Object;
//using FishNet.Connection;
//using FishNet;
//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.UI.BoundsControl;

//public class FNetObjectManipulatorOwnership : NetworkBehaviour
//{
//    /// <summary>
//    /// This script is to be attached to Grabbable or GameObjects with Object Manipulators to allow their NetworkTransform's ownership to update seamlessly across multiplayer
//    /// </summary>

//    [SerializeField]
//    [Tooltip("You may leave this blank by default if your ObjectManipulator is on the same GameObject, else drop your ObjectManipulator if it is on another GameObject!")]
//    private ObjectManipulator objectManipulator;
//    [SerializeField]
//    [Tooltip("You may leave this blank by default if your NetworkTransform is on the same GameObject, else drop your NetworkTransform if it is on another GameObject!")]
//    private NetworkTransform networkTransform;
//    [Tooltip("You may leave this blank by default if your BoundsControl is on the same GameObject, else drop your BoundsControl if it is on another GameObject!")]
//    private BoundsControl boundsControl;

//    private void Awake()
//    {
//        if (objectManipulator == null)
//            objectManipulator = GetComponent<ObjectManipulator>();

//        if (networkTransform == null)
//            networkTransform = GetComponent<NetworkTransform>();

//        if (boundsControl == null)
//            boundsControl = GetComponent<BoundsControl>();

//        objectManipulator.OnManipulationStarted.AddListener(UpdateOwnership);
//        objectManipulator.OnManipulationEnded.AddListener(RemoveOwnership);
//    }

//    public void UpdateOwnership(ManipulationEventData arg0)
//    {
//        ServerRequestOwnership(networkTransform.NetworkObject, InstanceFinder.NetworkManager.ClientManager.Connection);
//    }

//    [ServerRpc(RequireOwnership = false)]
//    private void ServerRequestOwnership(NetworkObject nob, NetworkConnection netCon)
//    {
//        nob.GiveOwnership(netCon);
//        ObserversUpdateManipulators(false);
//        LibraryManager.Instance.ServerUpdateLibraryObjectsManipulated(true, objectManipulator.gameObject);
//    }

//    [ObserversRpc(IncludeOwner = false)]
//    private void ObserversUpdateManipulators(bool _state)
//    {
//        objectManipulator.enabled = _state;
//        boundsControl.enabled = _state;

//        //if (!_state)
//        //    boundsControl.HighlightWires();
//        //else
//        //    boundsControl.UnhighlightWires();

//        LibraryManager.Instance.UpdateLibraryObjectsManipulated(!_state, objectManipulator.gameObject);
//    }

//    private void RemoveOwnership(ManipulationEventData arg0)
//    {
//        ServerRemoveOwnership(networkTransform.NetworkObject);
//    }

//    [ServerRpc]
//    private void ServerRemoveOwnership(NetworkObject nob)
//    {
//        nob.RemoveOwnership();
//        ObserversUpdateManipulators(true);
//        LibraryManager.Instance.ServerUpdateLibraryObjectsManipulated(false, objectManipulator.gameObject);
//    }
//}