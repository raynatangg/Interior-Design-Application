using Dissonance;
using MixedReality.Toolkit;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicControl : MonoBehaviour
{
    public DissonanceComms DissonanceComms;

    private void OnEnable() {
        DissonanceComms = GameObject.Find("DissonanceSetup").GetComponent<DissonanceComms>();
    }

    public void ToggleMuted(bool isMuted) {
        DissonanceComms.IsMuted = isMuted;
    }
}
