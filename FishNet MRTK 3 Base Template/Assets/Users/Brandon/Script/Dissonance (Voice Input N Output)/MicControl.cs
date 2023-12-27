using Dissonance;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicControl : MonoBehaviour
{
    public DissonanceComms DissonanceComms;

    public void ToggleMuted(bool isMuted) {
        DissonanceComms.IsMuted = isMuted;
    }
}
