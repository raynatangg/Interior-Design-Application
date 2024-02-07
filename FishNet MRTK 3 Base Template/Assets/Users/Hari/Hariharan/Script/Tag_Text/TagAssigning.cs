using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TagAssigning : Singleton<TagAssigning>//same as color assinging script - for startup tag text only
{
    public TMP_Text textMeshProField;
    public string newtext;

    void Start()
    {
        textMeshProField.text = newtext;
    }
}
