using MixedReality.Toolkit;
using MixedReality.Toolkit.SpatialManipulation;
using UnityEngine;
using UnityEngine.XR;

public class ColorPanelPosition : MonoBehaviour {
    [SerializeField] GameObject handMenu;
    [SerializeField] GameObject panel;

    Vector3 offset = new Vector3(0, 0, 0);
    SolverHandler solverHandler;
    PlayerScript playerScript;

    private void Start() {
        solverHandler = handMenu.GetComponent<SolverHandler>();
        playerScript = GetComponent<PlayerScript>();
    }

    private void Update() {
        UpdatePanelPosition();
        Checking();
    }

    public void Checking() {
        if (handMenu.activeInHierarchy) {
            bool isDrawingState = playerScript.currentState == TypeOfState.Drawing;

            if (isDrawingState) {
                panel.SetActive(true);
                UpdatePanelPosition();
            } else if (!isDrawingState) {
                panel.SetActive(false);
            }
        } else if (panel.activeSelf) {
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
            newPosition = handMenu.transform.position + (handMenuRight * .14f) + (handMenu.transform.up * offset.y) + (handMenu.transform.forward * offset.z);
        } else {
            newPosition = handMenu.transform.position - (handMenuRight * .2f) + (handMenu.transform.up * offset.y) + (handMenu.transform.forward * offset.z);
        }

        panel.transform.position = newPosition;
        panel.transform.rotation = handMenu.transform.rotation;
    }
}