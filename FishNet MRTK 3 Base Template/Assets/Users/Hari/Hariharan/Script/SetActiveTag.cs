using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetActiveTag : MonoBehaviour
{

    [SerializeField]
    private GameObject tagObj;

    public void SetOnTag()
    {
        //if (PlayerInstance.instance.playerScript.currentState == TypeOfState.Deleting) return;
        tagObj.SetActive(true);
    }
}
