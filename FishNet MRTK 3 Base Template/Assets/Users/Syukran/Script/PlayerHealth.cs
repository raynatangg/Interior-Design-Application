using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class PlayerHealth : NetworkBehaviour
{
    [SyncVar] public int health = 10;
    public GameObject cameraSpectate;
    public GameObject ViewPoint;
    public GameObject bodyPlayer;

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!base.IsOwner)
            GetComponent<PlayerHealth>().enabled = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            UpdateHealth(this, -5);
        }

        if (health <= 0)
        {
            cameraSpectate.SetActive(true);
            ViewPoint.SetActive(false);
            bodyPlayer.SetActive(false);

            Despawn(bodyPlayer);
            Despawn(ViewPoint);
        }
    }

    [ServerRpc]
    public void UpdateHealth(PlayerHealth script, int amountToChange)
    {
        script.health += amountToChange;
    }


    [ServerRpc(RequireOwnership = false)]
    public void DespawnObject(GameObject obj)
    {
        ServerManager.Despawn(obj);
    }
}
