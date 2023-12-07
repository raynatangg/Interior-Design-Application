//using FishNet;
//using Microsoft.MixedReality.Toolkit.UI;
//using Microsoft.MixedReality.Toolkit.Utilities;
//using System.Collections;
//using System.Collections.Generic;
//using System.Net;
//using UnityEngine;

//public class LobbyManager : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static LobbyManager _Instance;
//    public static LobbyManager Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<LobbyManager>();

//            return _Instance;
//        }
//        set
//        {
//            _Instance = value;
//        }
//    }
//    #endregion

//    [Header("Multi-session Properties")]
//    public GameObject multiSessionPanel;
//    public Transform roomContainer;
//    public GridObjectCollection roomContainerGridCollection;
//    public GameObject roomItemPrefab;
//    public Interactable joinButton;

//    private int selectedRoomPort = 7770;
//    private string selectedIpAddress = "172.0.0.1";
//    [SerializeField]
//    public List<LobbyRoomItem> roomListButtons = new List<LobbyRoomItem>();
//    ClientDiscovery clientDiscovery;

//    [Space(10)]
//    [Header("Single Session Only Properties")]
//    public GameObject awaitingServerPanel;

//    private void Awake()
//    {
//        InstructionManager.Instance.appDetailsContainer.SetActive(false);
//    }

//    public void InitializeLobbyManager(bool allowMultipleSession)
//    {
//        if (clientDiscovery == null) clientDiscovery = FindObjectOfType<ClientDiscovery>();

//        if (allowMultipleSession)
//        {
//            InitializeListButtons();
//            joinButton.OnClick.AddListener(() => JoinRoom(selectedIpAddress, selectedRoomPort));

//            multiSessionPanel.SetActive(true);
//            awaitingServerPanel.SetActive(false);
//        }
//        else
//        {
//            //awaitingServerPanel.SetActive(true);
//            awaitingServerPanel.SetActive(false);
//            multiSessionPanel.SetActive(false);
//        }
//    }

//    void InitializeListButtons()
//    {
//        //Creates all preset server buttons and bind to port first, when running discovery as client, simple set active the buttons that corresponds the port found
//        //for (int i = 0; i < clientDiscovery.serverHost.portRange; i++)
//        //{
//        //    GameObject roomListItem = Instantiate(roomItemPrefab, roomContainer);
//        //    LobbyRoomItem roomListing = roomListItem.GetComponent<LobbyRoomItem>();
//        //    roomListItem.GetComponent<Interactable>().OnClick.AddListener(() => OnRoomItemSelected(roomListItem.GetComponent<Interactable>()));
//        //    roomListing.port = InstanceFinder.TransportManager.Transport.GetPort() + i; //Advertising server is 100 more than Transport server
//        //    roomListing.ipAddress = "";
//        //    roomListing.roomNameText.text = GetRoomName(InstanceFinder.TransportManager.Transport.GetPort() + i);

//        //    roomListButtons.Add(roomListing);
//        //    roomListing.gameObject.SetActive(false);
//        //}
//    }

//    public void JoinRoom(string _ipAddress)
//    {
//        InstanceFinder.ClientManager.StartConnection(_ipAddress);
//    }

//    public void JoinRoom(string _ipAddress, int _port)
//    {
//        //clientDiscovery.StopSearchingForServers();
//        clientDiscovery.StopAllCoroutines();

//        InstanceFinder.TransportManager.Transport.SetPort((ushort)_port);
//        InstanceFinder.ClientManager.StartConnection(_ipAddress);
//    }

//    public void UpdateList(List<ClientDiscovery.ServerList> serverList)
//    {
//        for (int i = 0; i < serverList.Count; i++)
//        {
//            roomListButtons[i].ipAddress = serverList[i].ipAddress;
//            roomListButtons[i].gameObject.SetActive(serverList[i].isFound);
//        }

//        roomContainerGridCollection.UpdateCollection();
//    }

//    public string GetRoomName(int _port)
//    {
//        //Returns a proper room name convention via the port
//        string name = "Room ";

//        name = name + ((_port - InstanceFinder.TransportManager.Transport.GetPort()) + 1);

//        return name;
//    }

//    public void OnRoomItemSelected(Interactable _roomListItemButton)
//    {
//        // Only one RoomItemPrefab toggle can be toggled/selected at once

//        if (_roomListItemButton.IsToggled)
//        {
//            selectedRoomPort = _roomListItemButton.gameObject.GetComponent<LobbyRoomItem>().port;
//            selectedIpAddress = _roomListItemButton.gameObject.GetComponent<LobbyRoomItem>().ipAddress;

//            //Disable all other room item toggles
//            for (int i = 0; i < roomListButtons.Count; i++)
//            {
//                if (roomListButtons[i].GetComponent<LobbyRoomItem>().port != selectedRoomPort)
//                    roomListButtons[i].gameObject.GetComponent<Interactable>().IsToggled = false;
//            }

//            joinButton.IsEnabled = true;
//        }
//        else
//        {
//            selectedRoomPort = InstanceFinder.TransportManager.Transport.GetPort();
//            selectedIpAddress = "172.0.0.1";

//            joinButton.IsEnabled = false;
//        }
//    }

//    #region On ApplicationEnd Stop Coroutines
//    private void OnDisable()
//    {
//        StopAllCoroutines();
//    }

//    private void OnDestroy()
//    {
//        StopAllCoroutines();

//    }

//    private void OnApplicationQuit()
//    {
//        StopAllCoroutines();

//    }
//    #endregion
//}