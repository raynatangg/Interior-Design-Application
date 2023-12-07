//using FishNet.Connection;
//using FishNet.Object;
//using System.Collections;
//using UnityEngine;

//public class DissonanceReferencesInitialiser : NetworkBehaviour
//{
//    private Coroutine setupCoroutine = null;

//    public override void OnOwnershipClient(NetworkConnection prevOwner)
//    {
//        base.OnOwnershipClient(prevOwner);

//        if (base.IsOwner)
//        {
//            if (setupCoroutine != null)
//            {
//                StopCoroutine(setupCoroutine);
//                setupCoroutine = null;
//            }

//            setupCoroutine = StartCoroutine(CallbackOnSceneLoaded());
//        }
//    }

//    private void OnDisable()
//    {
//        if (setupCoroutine != null)
//        {
//            StopCoroutine(setupCoroutine);
//            setupCoroutine = null;
//        }
//    }

//    private IEnumerator CallbackOnSceneLoaded()
//    {
//        yield return new WaitUntil(() => DissonanceReferences.Instance != null);
//        DissonanceReferences.Instance.SetPlayerPrefab(this.gameObject);
//    }
//}
