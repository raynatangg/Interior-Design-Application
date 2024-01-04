using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : MonoBehaviour
{
    public Model_SO objData;

    public void DeleteCheck() {
        if (PlayerState.instance.currentState != TypeOfState.Deleting) return;
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, "");
        TemperoryScript.instance.deleteObj = this.gameObject;
    }
}
