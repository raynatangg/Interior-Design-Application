//using FishNet;
//using FishNet.Connection;
//using FishNet.Object;
//using MixedReality.Toolkit.SpatialManipulation;
////using Microsoft.MixedReality.Toolkit.UI;
////using Microsoft.MixedReality.Toolkit.UI.BoundsControl;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class LibraryManager : NetworkBehaviour {
//    #region Singleton Declaration
//    private static LibraryManager _Instance;
//    public static LibraryManager Instance {
//        get {
//            if (!_Instance)
//                _Instance = FindObjectOfType<LibraryManager>();

//            return _Instance;
//        }
//    }
//    #endregion

//    //NOTE: Local (Non-networked) Variables
//    [SerializeField] Transform spawnPoint;
//    [SerializeField] float spawnLockDelay;

//    bool isSelectOrDelete = false;
//    bool canSpawn = true; //To prevent multiple users from spawning objects at the same time, we implement a network lock

//    // NOTE: Client Variables
//    [SerializeField] List<GameObject> libraryObjectsInScene = new List<GameObject>(); //Keep track of library objects spawned
//    [SerializeField] List<GameObject> libraryObjectsManipulated = new List<GameObject>(); //Keep track of current object being interacted by other clients

//    // NOTE: Server Variables
//    private List<GameObject> serverSpawnedLibraryObjects = new List<GameObject>();
//    private List<GameObject> serverManipulatedLibraryObjects = new List<GameObject>();

//    //[Space(10)]
//    //public BoxDisplayConfiguration boxDisplayConfiguration;
//    //public Material selectMaterial;
//    //public Material deleteMaterial;

//    public override void OnStartClient() {
//        base.OnStartClient();

//        UpdateAlreadySpawnedLibraryObjects();
//    }

//    [ServerRpc(RequireOwnership = false)]
//    private void UpdateAlreadySpawnedLibraryObjects(NetworkConnection conn = null) {
//        StartCoroutine(WaitForNetworkUpdatesFromClients(conn));
//    }

//    private IEnumerator WaitForNetworkUpdatesFromClients(NetworkConnection conn) {
//        yield return new WaitForEndOfFrame();

//        TargetUpdateAlreadySpawnedLibraryObjects(conn, serverSpawnedLibraryObjects, serverManipulatedLibraryObjects);
//    }

//    [TargetRpc]
//    private void TargetUpdateAlreadySpawnedLibraryObjects(NetworkConnection target,
//        List<GameObject> spawnedLibraryObjects, List<GameObject> manipulatedLibraryObjects) {
//        for (int i = 0; i < spawnedLibraryObjects.Count; i++) {
//            int currentIndex = i;
//            spawnedLibraryObjects[i].GetComponent<ObjectManipulator>().OnManipulationStarted.AddListener(delegate { OnObjectToDespawnSelected(spawnedLibraryObjects[currentIndex]); });
//            libraryObjectsInScene.Add(spawnedLibraryObjects[i]);

//            if (manipulatedLibraryObjects.Contains(spawnedLibraryObjects[i])) {
//                spawnedLibraryObjects[i].GetComponent<Collider>().enabled = false;
//                spawnedLibraryObjects[i].GetComponent<BoundsControl>().enabled = false;
//            } else {
//                spawnedLibraryObjects[i].GetComponent<Collider>().enabled = isSelectOrDelete;
//                spawnedLibraryObjects[i].GetComponent<BoundsControl>().enabled = isSelectOrDelete;
//            }
//        }

//        libraryObjectsManipulated.AddRange(manipulatedLibraryObjects);
//    }

//    #region Spawning of Object from Library
//    public void SpawnItem(GameObject _itemToSpawn) {
//        if (canSpawn) {
//            ServerRPC_SpawnItem(_itemToSpawn, AnchorContentController.Instance.containerGameObject.transform);
//        }
//    }

//    [ServerRpc(RequireOwnership = false)]
//    private void ServerRPC_SpawnItem(GameObject _itemToSpawn, Transform _parent) {
//        GameObject spawnedObject = Instantiate(_itemToSpawn, _parent);
//        InstanceFinder.ServerManager.Spawn(spawnedObject);
//        serverSpawnedLibraryObjects.Add(spawnedObject);

//        ObserversRPC_SpawnItem(spawnedObject);
//    }

//    [ObserversRpc]
//    private void ObserversRPC_SpawnItem(GameObject _spawnedObject) {
//        _spawnedObject.transform.localPosition = spawnPoint.localPosition;
//        _spawnedObject.GetComponent<ObjectManipulator>().OnManipulationStarted.AddListener(delegate { OnObjectToDespawnSelected(_spawnedObject); });
//        libraryObjectsInScene.Add(_spawnedObject);

//        // If local user is currently in Select or Delete mode, other users spawning prefab objects from Library panel will have the spawned item's Collider and BoundsControl enabled
//        if (isSelectOrDelete) {
//            _spawnedObject.GetComponent<Collider>().enabled = isSelectOrDelete;
//            _spawnedObject.GetComponent<BoundsControl>().enabled = isSelectOrDelete;
//        }

//        canSpawn = false;
//        StartCoroutine(SpawnDelayTimer());
//    }

//    IEnumerator SpawnDelayTimer() {
//        yield return new WaitForSeconds(spawnLockDelay);

//        canSpawn = true;
//    }
//    #endregion

//    #region Despawning of Library objects in scene
//    public void OnObjectToDespawnSelected(GameObject _itemToDespawn) {
//        if (HandMenuController.Instance.DeleteToggle.IsToggled) {
//            ServerRPC_DespawnItem(_itemToDespawn);
//        }
//    }

//    [ServerRpc(RequireOwnership = false)]
//    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
//        ObserversRPC_DespawnItem(_itemToDespawn);
//        //libraryObjectsInScene.Remove(_itemToDespawn);
//        serverSpawnedLibraryObjects.Remove(_itemToDespawn);

//        InstanceFinder.ServerManager.Despawn(_itemToDespawn);
//    }

//    [ObserversRpc]
//    private void ObserversRPC_DespawnItem(GameObject _itemToDespawn) {
//        libraryObjectsInScene.Remove(_itemToDespawn);
//    }

//    [ServerRpc(RequireOwnership = false)]
//    public void ServerRPC_DespawnAll() {
//        for (int i = 0; i < libraryObjectsInScene.Count; i++) {
//            InstanceFinder.ServerManager.Despawn(libraryObjectsInScene[i]);
//        }

//        //libraryObjectsInScene = new List<GameObject>();
//        serverSpawnedLibraryObjects = new List<GameObject>();
//        serverManipulatedLibraryObjects = new List<GameObject>();
//        ObserversRPC_DespawnAll();
//    }


//    [ObserversRpc]
//    private void ObserversRPC_DespawnAll() {
//        libraryObjectsInScene = new List<GameObject>();
//    }
//    #endregion

//    public void OnHandMenuSelectOrDeleteToggle(bool isToggled, string mode) {
//        //To enable Collider and BoundsControl of scene objects when Select or Delete toggle is toggled
//        //Will not affect objects that are currently being manipulated by other clients

//        List<GameObject> libraryObjectsCanUpdate = new List<GameObject>(libraryObjectsInScene);

//        for (int i = 0; i < libraryObjectsManipulated.Count; i++) {
//            try {
//                libraryObjectsCanUpdate.Remove(libraryObjectsManipulated[i]);
//            } catch (Exception e) {

//            }
//        }

//        //switch (mode)
//        //{
//        //    case "Select":
//        //        boxDisplayConfiguration.BoxMaterial = selectMaterial;
//        //        break;

//        //    case "Delete":
//        //        boxDisplayConfiguration.BoxMaterial = deleteMaterial;
//        //        break;
//        //}

//        for (int i = 0; i < libraryObjectsCanUpdate.Count; i++) {
//            libraryObjectsCanUpdate[i].GetComponent<Collider>().enabled = isToggled;
//            libraryObjectsCanUpdate[i].GetComponent<BoundsControl>().enabled = isToggled;
//            libraryObjectsCanUpdate[i].GetComponent<BoundsControl>().UpdateBounds();
//        }

//        isSelectOrDelete = isToggled;
//    }

//    public void UpdateLibraryObjectsManipulated(bool isAdd, GameObject item) {
//        if (isAdd)
//            libraryObjectsManipulated.Add(item);
//        else
//            libraryObjectsManipulated.Remove(item);
//    }

//    public void ServerUpdateLibraryObjectsManipulated(bool isAdd, GameObject item) {
//        if (isAdd)
//            serverManipulatedLibraryObjects.Add(item);
//        else
//            serverManipulatedLibraryObjects.Remove(item);
//    }
//}