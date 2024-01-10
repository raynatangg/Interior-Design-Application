using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class TagUpdate : NetworkBehaviour {
    [SerializeField] TMP_InputField nameInput;

    public delegate void TagUpdateDelegate(string name);
    public static TagUpdateDelegate tagUpdate;


    public void UpdatingTag()
    {
        if (IsOwner)
            tagUpdate?.Invoke(nameInput.text);
    }

}
