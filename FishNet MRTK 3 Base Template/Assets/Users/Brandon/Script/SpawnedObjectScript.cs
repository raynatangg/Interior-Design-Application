using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : MonoBehaviour
{
    public Model_SO objData;

    public void DeleteCheck(PlayerScript player) {
        if (player.currentState != TypeOfState.Deleting) return;
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, "");
        TemperoryScript.instance.deleteObj = this.gameObject;
    }
}
