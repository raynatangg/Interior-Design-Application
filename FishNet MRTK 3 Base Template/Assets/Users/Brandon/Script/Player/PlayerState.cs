using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum TypeOfState {
    Drawing,
    Default,
    Deleting
}
public class PlayerState : MonoBehaviour
{
    public static PlayerState instance;

    private void Awake() {
        instance = this; 
    }

    public TypeOfState currentState;

    public void SwitchMode(int state) {
        switch(state) {
            case 1: currentState = TypeOfState.Drawing; break;
            case 0: currentState = TypeOfState.Default; break;
            case 2: currentState = TypeOfState.Deleting; break;
        }
    }
}
