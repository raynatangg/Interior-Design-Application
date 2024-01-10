using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class TagUpdate : NetworkBehaviour {
    [SerializeField] TMP_InputField nameInput;
    //private NetworkObject networkObject;

    //public delegate void TagUpdateDelegate(string name, int ntObj_ID);
    //public static TagUpdateDelegate tagUpdate;

    //private void Awake()
    //{
    //    networkObject = GetComponent<NetworkObject>();
    //}
    //public void UpdatingTag()
    //{
    //    //if (base.IsOwner)

    //        tagUpdate?.Invoke(nameInput.text, networkObject.ObjectId);
    //}

}
