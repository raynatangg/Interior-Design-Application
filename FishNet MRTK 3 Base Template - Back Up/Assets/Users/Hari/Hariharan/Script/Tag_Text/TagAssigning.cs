using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TagAssigning : Singleton<TagAssigning>//For assigning at beginning only
{
    public TMP_Text textMeshProField;
    public string newtext;

    void Start()
    {
        textMeshProField.text = newtext;
    }
}
