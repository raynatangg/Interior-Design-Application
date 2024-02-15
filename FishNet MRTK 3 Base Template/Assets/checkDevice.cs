using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkDevice : MonoBehaviour
{
    public bool isSpectator = false;
    public GameObject deviceCheck;
    public Camera EmptyCamera;
    public GameObject coachInitPos;

   void Start()
    {
        //Debug.LogError("B");
//#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        if (isSpectator)
        {
            deviceCheck.SetActive(true);
            //ServerBroadCasting.Instance.onUpdatePlayerList += SpectatorCheckPlayerList2;
            //StartCoroutine(SpectatorCheckPlayerList());
        }
        else
        {
            deviceCheck.SetActive(false);
            if(coachInitPos) coachInitPos.SetActive(false);
        }
//#else
//        deviceCheck.SetActive(false);
//#endif
    }

    public void EmptyButtonCamera()
    {
        EmptyCamera.enabled = true;
        //Debug.Log("Camera sini patut buka");
    }

    public void UnEmptyButtonCamera()
    {
        EmptyCamera.enabled = false;
    }


    IEnumerator SpectatorCheckPlayerList()
    {
        while (isSpectator)
        {
            yield return new WaitForSeconds(0.5f);
            ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
        }

    }

    void SpectatorCheckPlayerList2(List<PlayerInfoClass> _playerList)
    {
        if (isSpectator)
        {
            ServerBroadCasting.Instance.ClientBroadCastPlayerListRequest();
        }

    }
}
