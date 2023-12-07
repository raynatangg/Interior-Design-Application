using MixedReality.Toolkit.SpatialManipulation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManipulationTest : MonoBehaviour
{
    ObjectManipulator objectManipulator;

    // Start is called before the first frame update
    void Start()
    {
        objectManipulator = gameObject.AddComponent<ObjectManipulator>();
        //objectManipulator.ConstraintsManager.OnManipulationStarted(TestingOnBeingGrab());
    }

    public void TestingOnBeingGrab() {
        Debug.Log("Start");
    }

    public void TestingOnLetGo() {
        Debug.Log("End");
    }
}
