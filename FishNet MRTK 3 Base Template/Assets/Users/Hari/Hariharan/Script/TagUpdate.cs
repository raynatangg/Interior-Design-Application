using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TagUpdate : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInput;

    public delegate void TagUpdateDelegate(string name);
    public static TagUpdateDelegate tagUpdate;


    public void UpdatingTag()
    {
        tagUpdate?.Invoke(nameInput.text);
    }

}
