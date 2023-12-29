using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Testing : NetworkBehaviour {
    [SerializeField] GameObject game;

    public override void OnStartClient() {
        base.OnStartClient();
        game.SetActive(true);
    }
}
