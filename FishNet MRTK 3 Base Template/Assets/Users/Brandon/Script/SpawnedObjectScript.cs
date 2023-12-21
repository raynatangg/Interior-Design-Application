using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : MonoBehaviour
{
    public InventoryItem objData;

    public void DeleteCheck() {
        if (PlayerState.instance.currentState != TypeOfState.Deleting) return;
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.itemType, "");
        TemperoryScript.instance.deleteObj = this.gameObject;
    }
}
