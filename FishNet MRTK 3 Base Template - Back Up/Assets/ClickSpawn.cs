//using Microsoft.MixedReality.Toolkit;
//using Microsoft.MixedReality.Toolkit.Input;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ClickSpawn : MonoBehaviour, IMixedRealityPointerHandler
//{
//    public GameObject spawnObject;
//    public InputSourceType sourceType = InputSourceType.Hand;
//    // Start is called before the first frame update
//    void OnEnable()
//    {
//        MixedRealityToolkit.InputSystem.Register(gameObject);

//    }

//    private void OnDisable()
//    {
//        if (MixedRealityToolkit.InputSystem != null)
//        {
//            MixedRealityToolkit.InputSystem.Unregister(gameObject);
//        }
//    }

//    public void OnPointerDown(MixedRealityPointerEventData eventData)
//    {
//    }

//    public void OnPointerDragged(MixedRealityPointerEventData eventData)
//    {
//    }

//    public void OnPointerUp(MixedRealityPointerEventData eventData)
//    {
//        if (spawnObject != null && eventData.InputSource.SourceType == sourceType)
//        {
//            var spawn = Instantiate(spawnObject);
//            var result = eventData.Pointer.Result;
//            if (result != null)
//            {
//                spawn.transform.position = result.Details.Point;
//            }
//        }
//    }

//    public void OnPointerClicked(MixedRealityPointerEventData eventData)
//    {
//    }
//}