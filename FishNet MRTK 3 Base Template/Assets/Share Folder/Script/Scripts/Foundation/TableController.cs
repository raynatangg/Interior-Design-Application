//using Microsoft.MixedReality.Toolkit.UI;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class TableController : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static TableController _Instance;
//    public static TableController Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<TableController>();

//            return _Instance;
//        }
//    }
//    #endregion

//    [Header("Table Locking")]
//    public ButtonConfigHelper lockTableButton;
//    public Collider tableTopCollider;
//    bool tableIsLocked = false;
//    public GameObject lockedQuad;
//    public GameObject unlockedQuad;

//    [Header("Recentre")]
//    public Transform container; //Scene's root object, aka "container" in scene
//    float recentreDuration = .5f;
//    bool isRecentering = false; //Prevents accidental multiple recentering while container is lerping

//    [Header("Snap To Floor")]
//    public LayerMask spatialAwarenessLayer;
//    bool isSnapping = false;

//    private void Awake()
//    {
//        if (container == null)
//            container = AnchorContentController.Instance.containerGameObject.transform;
//    }

//    public void LockTableButtonOnClick()
//    {
//        if (tableIsLocked)
//        {
//            tableIsLocked = false;
//            tableTopCollider.enabled = true;
//            lockTableButton.MainLabelText = "Lock";
//            lockedQuad.SetActive(true);
//            unlockedQuad.SetActive(false);
//        }
//        else
//        {
//            tableIsLocked = true;
//            tableTopCollider.enabled = false;
//            lockTableButton.MainLabelText = "Unlock";
//            lockedQuad.SetActive(false);
//            unlockedQuad.SetActive(true);
//        }
//    }

//    public void RecentreOnClick()
//    {
//        if (!isRecentering)
//        {
//            isRecentering = true;
//            StartCoroutine(RecentreLerp());
//        }
//    }

//    private IEnumerator RecentreLerp()
//    {
//        float floorPosition = GetFloorPosition();
//        Vector3 initialPosition = container.localPosition;
//        Vector3 initialRotation = container.localEulerAngles;

//        Vector3 targetPosition = new Vector3(Camera.main.transform.forward.x * 1.4f, 0, Camera.main.transform.forward.z * 1.4f);
//        targetPosition = targetPosition + new Vector3(Camera.main.transform.localPosition.x, floorPosition, Camera.main.transform.localPosition.z);
//        Quaternion targetRotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);

//        float currentLerpTime = 0f;

//        while (currentLerpTime < recentreDuration)
//        {
//            currentLerpTime += Time.deltaTime;

//            float t = currentLerpTime / recentreDuration;

//            container.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);
//            container.localRotation = Quaternion.Lerp(Quaternion.Euler(initialRotation), targetRotation, t);

//            yield return null;
//        }

//        isRecentering = false;
//    }

//    public void SnapToFloorOnClick()
//    {
//        if (!isSnapping)
//        {
//            isSnapping = true;
//            StartCoroutine(SnapToFloorLerp());
//        }
//    }

//    private float GetFloorPosition()
//    {
//        RaycastHit hit;
//        float heightPosition = AnchorContentController.Instance.originalPosition.y;
//        Vector3 currentTablePosWithUserHeight = new Vector3(AnchorContentController.Instance.containerGameObject.transform.position.x, Camera.main.transform.position.y, AnchorContentController.Instance.containerGameObject.transform.position.z);
//        //Casts a raycast from the table's X & Z position at user's head height to the ground, in order to get the ground's Y value
//        //Reason for using user's head Y position is because, if using table's XYZ and raycasting down even when already on ground, table might go below ground level!

//        if (Physics.Raycast(currentTablePosWithUserHeight, Vector3.down * 3, out hit, Mathf.Infinity, spatialAwarenessLayer))
//        {
//            heightPosition = hit.point.y;
//        }

//        return heightPosition;
//    }

//    private IEnumerator SnapToFloorLerp()
//    {
//        float floorPosition = GetFloorPosition();
//        Vector3 initialPosition = container.localPosition;

//#if UNITY_EDITOR
//        Vector3 targetPosition = new Vector3(initialPosition.x, AnchorContentController.Instance.originalPosition.y, initialPosition.z);
//#else
//        Vector3 targetPosition = new Vector3(initialPosition.x, floorPosition, initialPosition.z);
//#endif

//        float currentLerpTime = 0f;

//        while (currentLerpTime < recentreDuration)
//        {
//            currentLerpTime += Time.deltaTime;

//            float t = currentLerpTime / recentreDuration;

//            container.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);

//            yield return null;
//        }

//        isSnapping = false;
//    }
//}