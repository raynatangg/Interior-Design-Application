using MixedReality.Toolkit;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class ColorPanelPosition : MonoBehaviour
{
    [SerializeField] GameObject handMenu;
    [SerializeField] GameObject panel;
    [SerializeField] Vector3 offset = new Vector3(0, 0, 0);

    SolverHandler solverHandler;

    private void Start() {
        solverHandler = handMenu.GetComponent<SolverHandler>();
    }

    private void Update() {
        Checking();
    }

    private void Checking() {
        if (!handMenu.activeSelf) {
            panel.SetActive(false);
        }
    }

    private void UpdatePanelPosition() {
        XRNode? hand = solverHandler.CurrentTrackedHandedness.ToXRNode();

        bool shouldPositionToLeft = hand == XRNode.LeftHand;
        PositionPanel(shouldPositionToLeft);
    }

    private void PositionPanel(bool positionToLeft) {
        Vector3 handMenuRight = handMenu.transform.right;
        Vector3 newPosition;

        if (positionToLeft) {
            newPosition = handMenu.transform.position + (handMenuRight * .2f) + (handMenu.transform.up * offset.y) + (handMenu.transform.forward * offset.z);
        } else {
            newPosition = handMenu.transform.position - (handMenuRight * .2f) + (handMenu.transform.up * offset.y) + (handMenu.transform.forward * offset.z);
        }
        
        panel.transform.position = newPosition;
        panel.transform.rotation = handMenu.transform.rotation;
    }
}
