//using UnityEngine;

//public class PunPlayerHandMechanics : MonoBehaviour
//{
//    private PlayerHandMechanics playerHandMechanics;

//    private void Awake()
//    {
//        // Cache references
//        playerHandMechanics = GetComponent<PlayerHandMechanics>();

//        // Subscribe to reference's events
//        playerHandMechanics.OnHandUpdate += OnHandUpdateHandler;
//    }

//    private void OnHandUpdateHandler(string _hand, bool _isEnabled)

//    {
//        //photonView.RPC("PunRPC_OnHandUpdate", RpcTarget.Others, _hand, _isEnabled);
//    }

//    //[PunRPC]
//    //private void PunRPC_OnHandUpdate(string _hand, string _isEnabled)
//    //{
//    //    playerHandMechanics.UpdatePlayerHandState(_hand, bool.Parse(_isEnabled));
//    //}
//}
