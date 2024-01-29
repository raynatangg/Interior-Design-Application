using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AppDetailsManager : MonoBehaviour
{
    public TextMeshPro appNameLabel;
    public TextMeshPro appVersionLabel;

    private void Start()
    {
        appNameLabel.text = Application.productName;
        appVersionLabel.text = "Version " + Application.version;
    }
}
