//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using FishNet;
//using FishNet.Object;
//using FishNet.Connection;

//public class FishNetPlayerHandMechanics : NetworkBehaviour
//{
//    private PlayerHandMechanics playerHandMechanics;

//    private void Awake()
//    {
//        // Cache references
//        playerHandMechanics = GetComponent<PlayerHandMechanics>();

//        // Subscribe to reference's events
//        playerHandMechanics.OnHandUpdate += OnHandUpdateHandler;
//    }

//    // Calls a ServerRpc (requires authority)
//    private void OnHandUpdateHandler(string _hand, bool _isEnabled)
//    {
//        //Debug.Log($"OnHandUpdateHandler called: {_hand}, {_isEnabled}");
//        FishNetServerRPC_OnHandUpdate(_hand, _isEnabled, IsServer);
//    }

//    [ServerRpc]
//    private void FishNetServerRPC_OnHandUpdate(string _hand, bool _isEnabled, bool _isServer, NetworkConnection conn = null)
//    {
//       // Debug.Log($"ServerRPC Received: {_hand}, {_isEnabled}");
//       switch (_hand)
//        {
//            case "Left":
//                FishNetObserversRPC_OnLeftHandUpdate(_hand, _isEnabled, _isServer);
//                break;

//            case "Right":
//                FishNetObserversRPC_OnRightHandUpdate(_hand, _isEnabled, _isServer);
//                break;
//        }
//    }

//    // Sends right hand update to observers, exlcuding owner. Will buffer the last values saved, so users who join a session mid-way will
//    // see the hand update
//    [ObserversRpc(IncludeOwner = false, BufferLast = true)]
//    private void FishNetObserversRPC_OnRightHandUpdate(string _hand, bool _isEnabled, bool _isHost)
//    {
//        playerHandMechanics.UpdatePlayerHandState(_hand, _isEnabled, _isHost);
//    }

//    // Sends left hand update to observers, exlcuding owner. Will buffer the last values saved, so users who join a session mid-way will
//    // see the hand update
//    [ObserversRpc(IncludeOwner = false, BufferLast = true)]
//    private void FishNetObserversRPC_OnLeftHandUpdate(string _hand, bool _isEnabled, bool _isHost)
//    {
//        playerHandMechanics.UpdatePlayerHandState(_hand, _isEnabled, _isHost);
//    }
//}
