//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using FishNet;
//using TMPro;

//public class PlayerList : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static PlayerList _Instance;
//    public static PlayerList Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<PlayerList>();

//            return _Instance;
//        }
//    }

//    #endregion

//    bool isToggled = false;
//    [SerializeField] Button myToggleButton;
//    [SerializeField] Transform userList;
//    [SerializeField] GameObject userListUserItemPrefab;

//    List<GameObject> userListUserItems = new List<GameObject>();

//    private void Awake()
//    {
//        myToggleButton.onClick.AddListener(ToggleUserList);
//    }

//    void ToggleUserList()
//    {
//        isToggled = !isToggled;

//        userList.gameObject.SetActive(isToggled);

//        if (isToggled)
//            UpdateUsers();
//    }

//    public void UpdateUsers()
//    {
//        //Update Player Items in collection
//        for (int i = 0; i < userListUserItems.Count; i++)
//            Destroy(userListUserItems[i]);
//        userListUserItems.Clear();

//        FishNetPlayer[] players = FindObjectsOfType<FishNetPlayer>();
//        for (int i = 0; i < players.Length; i++)
//        {
//            if (!players[i].IsOwner) // Ignore Server's Player
//            {
//                //Create UserListUserItem to add into Server UI's current player list
//                GameObject t = Instantiate(userListUserItemPrefab, userList);
//                t.GetComponent<TextMeshProUGUI>().text = players[i].GetName();

//                Transform transform = players[i].transform;
//                t.GetComponentInChildren<Button>().onClick.AddListener(() => ServerCameraView.Instance.SetCameraView(transform));
                
//                userListUserItems.Add(t);
//            }
//        }

//        //Check if server's view was user that left's POV, reset if true
//    }
//}
