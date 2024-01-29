//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using FishNet.Object;
//using FishNet.Connection;
//using FishNet.Component.Transforming;
//using System;
//using FishNet.Object.Synchronizing;

//public class FishNetPlayer : NetworkBehaviour {
//    public delegate void PlayerDelegate();

//    [Header("General")]
//    [SerializeField] private string playerName;
//    [SerializeField] private GameObject crystal;
//    [SerializeField] private GameObject muteIcon;
//    [SerializeField] private GameObject deviceName;
//    [SerializeField] private GameObject avatar;
//    private Transform localMainCamera;
//    [SerializeField] private NetworkTransform networkTransform;

//    [SerializeField]
//    private TextMeshPro playerNameLabel;

//    [Header("Hands")]
//    public bool showHands;
//    public GameObject rightHand;
//    public GameObject leftHand;
//    [SerializeField] PlayerHandMechanics playerHandMechanics;

//    [Header("Avatar")]
//    [SerializeField] private List<AvatarMeshMaterialProperties> avatarMeshMaterialProperties;
//    [SerializeField] private Transform head;

//    [Header("Rotation Options")]
//    [SerializeField] private float yRotationRange = 30f;
//    [SerializeField] private float xzRotationRange = 30f;

//    [SyncVar(OnChange = nameof(OnAvatarIndexUpdate))]
//    private int avatarIndex = -1;

//    public override void OnOwnershipClient(NetworkConnection prevOwner) {
//        base.OnOwnershipClient(prevOwner);

//        if (base.IsOwner) {
//            Debug.Log($"PlayerIndex: {IntroductionSequence.Instance.playerAvatarIndex}");
//            ServerSetAvatarIndex(IntroductionSequence.Instance.playerAvatarIndex);
//        }

//    }

//    public override void OnStartClient() {
//        base.OnStartClient();

//        //Disable Player's Label and Crystal if isServer
//        if ((IsServer && IsOwner) || (base.Owner.ClientId == 0) || (IsOwner))
//            UpdatePlayerVisualState(false);

//        if (IsOwner) {
//            localMainCamera = Camera.main.transform;
//            playerHandMechanics.Initialise();
//        }

//        PlayerNameTracker.OnNameChange += PlayerNameTracker_OnNameChange;
//        PlayerNameTracker.SetName(IntroductionSequence.Instance.playerName);

//#if !UNITY_WSA
//        //Short Delay to allow server to receive clients names to update on Server UI
//        StartCoroutine(UpdateServerUserListDelay());
//#endif
//    }

//    IEnumerator UpdateServerUserListDelay() {
//        yield return new WaitForSeconds(1f);

//        if (PlayerList.Instance != null)
//            PlayerList.Instance.UpdateUsers();
//    }

//    private void OnApplicationPause(bool pause) {
//        if (pause == true)
//            FishNet.InstanceFinder.ClientManager.StopConnection();
//    }

//    public override void OnStopClient() {
//        base.OnStopClient();
//        PlayerNameTracker.OnNameChange -= PlayerNameTracker_OnNameChange;
//    }

//    private void PlayerNameTracker_OnNameChange(NetworkConnection arg1, string arg2) {
//        if (arg1 != base.Owner)
//            return;

//        SetName();
//    }

//    private void Start() {
//#if UNITY_WSA
//        playerHandMechanics = GetComponent<PlayerHandMechanics>();
//        playerHandMechanics.enabled = showHands;
//#endif
//        rightHand.SetActive(playerHandMechanics.ShowHandBySideWhenDisabled);
//        leftHand.SetActive(playerHandMechanics.ShowHandBySideWhenDisabled);

//        transform.parent = AnchorContentController.Instance.containerGameObject.transform;

//        if (DebugWindowClient.Instance != null) DebugWindowClient.Instance.UpdateValues(); //Debug Panel Update
//    }

//    private void OnDestroy() {
//#if UNITY_WSA
//        if (DebugWindowClient.Instance != null) DebugWindowClient.Instance.UpdateValues(); //Debug Panel Update
//#endif

//#if !UNITY_WSA
//        if (PlayerList.Instance != null)
//            PlayerList.Instance.UpdateUsers();

//        try
//        {
//            //Check Server Camera View
//            if (ServerCameraView.Instance.GetCurrentCameraViewTransform() == this.transform)
//            {
//                ServerCameraView.Instance.ResetCameraViewToDefault();
//            }
//        }
//        catch (Exception e)
//        {

//        }
//#endif
//    }

//    public void UpdatePlayerVisualState(bool _state) {
//        //Disable Player's Label and Crystal if isServer
//        if ((IsServer && IsOwner) || (base.Owner.ClientId == 0) || (IsOwner)) {
//            if (crystal != null)
//                crystal.SetActive(false);

//            deviceName.SetActive(false);

//            if (avatar != null)
//                avatar.SetActive(false);

//            return;
//        }

//        if (crystal != null)
//            crystal.SetActive(_state);

//        deviceName.SetActive(_state);

//        if (avatar != null)
//            avatar.SetActive(_state);

//        StartCoroutine(AllowPlayerObjectToTeleport());

//#if UNITY_WSA
//        //playerHandMechanics.enabled = showHands;
//#endif
//    }

//    public void SetName() {
//        string result = null;

//        if (base.Owner.IsValid)
//            result = PlayerNameTracker.GetPlayerName(base.Owner);

//        if (string.IsNullOrEmpty(result))
//            result = "Unnamed User";

//        if ((IsServer && IsOwner) || (base.Owner.ClientId == 0))
//            this.gameObject.name = "PlayerPrefab (Server)";
//        else
//            this.gameObject.name = "PlayerPrefab (" + result + ")";

//        playerNameLabel.text = result;
//    }

//    public string GetName() {
//        string result = "";

//        if (base.Owner.IsValid)
//            result = PlayerNameTracker.GetPlayerName(base.Owner);

//        return result;
//    }

//    private void Update() {
//        //if (crystal != null)
//        //{
//        //    //Crystal rotation
//        //    crystal.transform.Rotate(0, 0, 20 * Time.deltaTime);
//        //}

//        //Update transform based on local mixed reality camera
//        if (localMainCamera != null) {
//            UpdateAvatarTransforms();
//        }
//    }

//    void UpdateAvatarTransforms() {
//        transform.position = localMainCamera.position;

//        Vector3 projectedHeadForward = Vector3.ProjectOnPlane(localMainCamera.forward, transform.up);

//        if (projectedHeadForward == Vector3.zero)
//            return;

//        float forwardAngleDiff = Vector3.SignedAngle(transform.forward, projectedHeadForward, transform.up);
//        if (Mathf.Abs(forwardAngleDiff) > yRotationRange) {
//            float torsoAngleToRotate = (Mathf.Sign(forwardAngleDiff) > 0) ? (forwardAngleDiff - yRotationRange) : (forwardAngleDiff + yRotationRange);
//            transform.rotation = Quaternion.AngleAxis(torsoAngleToRotate, transform.up) * transform.rotation;
//        }

//        Vector3 upAngleAxis = Vector3.Cross(transform.up, localMainCamera.up);
//        float upAngleDiff = Vector3.SignedAngle(transform.up, localMainCamera.up, upAngleAxis);

//        if (Mathf.Abs(upAngleDiff) > xzRotationRange) {
//            head.rotation = Quaternion.AngleAxis(xzRotationRange - upAngleDiff, upAngleAxis) * localMainCamera.rotation;
//        } else {
//            head.rotation = localMainCamera.rotation;
//        }
//    }

//    IEnumerator AllowPlayerObjectToTeleport() {
//        /// <summary>
//        /// This function will allow all PlayerPrefabs present in the scene to momentarily snap and sync their transform across all sessions via FishNet's NetworkTransform teleport
//        /// If we do not do this, PlayerPrefabs do not sync due to AnchorContentController's HideContent() not fixing PlayerPrefabs new transform on ShowContent();
//        /// </summary>

//        float originalValue = networkTransform._teleportThreshold;

//        networkTransform._teleportThreshold = 0;

//        yield return new WaitForSeconds(1f);

//        networkTransform._teleportThreshold = originalValue;
//    }

//    #region Mute Icon
//    public void OnMuteUpdateHandler(bool _isMuted) {
//        FishNetServerRPC_OnMuteUpdate(_isMuted);
//    }

//    [ServerRpc]
//    private void FishNetServerRPC_OnMuteUpdate(bool _isMuted) {
//        FishNetObserversRPC_OnMuteUpdate(_isMuted);
//    }

//    [ObserversRpc(IncludeOwner = false, BufferLast = true)]
//    private void FishNetObserversRPC_OnMuteUpdate(bool _isMuted) {
//        muteIcon.SetActive(_isMuted);
//    }
//    #endregion

//    #region Avatar Index
//    [ServerRpc]
//    public void ServerSetAvatarIndex(int index) {
//        Debug.Log($"ServerSetAvatarIndex: {index}");
//        avatarIndex = index;
//    }

//    private void OnAvatarIndexUpdate(int prev, int next, bool asServer) {
//        if (!asServer)
//            UpdateAvatarMeshMaterialProperties(next);
//    }

//    private void UpdateAvatarMeshMaterialProperties(int index) {
//        if (index < 0 || index >= avatarMeshMaterialProperties[index].MeshMaterialProperties.Count) {
//            Debug.LogWarning("Avatar Index Out or Range");
//            return;
//        }

//        for (int i = 0; i < avatarMeshMaterialProperties[index].MeshMaterialProperties.Count; i++) {
//            var currentProperty = avatarMeshMaterialProperties[index].MeshMaterialProperties[i];

//            if (currentProperty.SkinnedMeshRenderer == null) {
//                Debug.LogWarning($"No SkinnedMeshRenderer assigned for {currentProperty.Name}");
//                return;
//            }

//            if (currentProperty.Mesh == null || currentProperty.SkinnedMeshRenderer == null) {
//                if (!IsOwner) {
//                    if (currentProperty.SkinnedMeshRenderer.enabled)
//                        currentProperty.SkinnedMeshRenderer.enabled = false;
//                }
//            } else {
//                currentProperty.SkinnedMeshRenderer.sharedMesh = currentProperty.Mesh;
//                currentProperty.SkinnedMeshRenderer.sharedMaterial = currentProperty.Material;

//                if (!IsOwner) {
//                    if (!currentProperty.SkinnedMeshRenderer.enabled)
//                        currentProperty.SkinnedMeshRenderer.enabled = true;
//                }
//            }
//        }
//    }
//    #endregion
//}

//[System.Serializable]
//public class AvatarMeshMaterialProperties {
//    public string Name;
//    public List<MeshMaterialProperties> MeshMaterialProperties;
//}

//[System.Serializable]
//public class MeshMaterialProperties {
//    public string Name;
//    public SkinnedMeshRenderer SkinnedMeshRenderer;
//    public Mesh Mesh;
//    public Material Material;
//}