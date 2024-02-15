using FishNet;
using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using FishNet.Managing;

public class LoginMenuController : MonoBehaviour
{
    [SerializeField] private MRTKTMPInputField _inputFieldIPAddress;
    [SerializeField] private MRTKTMPInputField _inputFieldUsername;
    [SerializeField] private Canvas _textErrorMessage;
    [SerializeField] private Canvas _wrongIPAddressErrorMessage;
    [SerializeField] private Canvas _IPAddressCanvas;
    [SerializeField] private Canvas _UsernameCanvas;

    [SerializeField] private Canvas _playerButtonPanel;

    [SerializeField] private PressableButton _submitIPAddress;
    [SerializeField] private PressableButton _submitUsername;

    public Action<string> OnNameChanged;
    public NetworkManager networkManager;



    //public bool isSpectator;
    //public GameObject closeCamera;
    //public Camera openCamera;

    //[SerializeField] private PlayerButton plButton;
    private void Start()
    {
        _submitIPAddress.OnClicked.AddListener(ConnectToServer);
        _submitUsername.OnClicked.AddListener(SubmitUsername);

        //plButton = new PlayerButton();
            
    }

    /// <summary>
    /// Submit IP Address
    /// </summary>
    public void ConnectToServer()
    {
        NullChecker nullChecker = new NullChecker();
        if (nullChecker.CheckEmptyText(_inputFieldIPAddress))
        {
            Debug.Log("inputfield is null");
            OnErrorMessage();
            return;
        }
        string[] splitValues = _inputFieldIPAddress.text.Split('.');
        if (splitValues.Length != 4)
        {
            Debug.Log("please enter the correct ip address");
            _wrongIPAddressErrorMessage.gameObject.SetActive(true);
            return;
        }

        byte tempForParsing;

        if(splitValues.All(r => byte.TryParse(r, out tempForParsing)))
        {
            Debug.Log("Correct pattern ip address");
            //APIConnection.Instance.OnLogin(_inputFieldIPAddress.text);
            ushort port = ushort.Parse("30000");
            networkManager.ClientManager.StartConnection(_inputFieldIPAddress.text, port);
            _IPAddressCanvas.gameObject.SetActive(false);

            if (Application.platform == RuntimePlatform.WSAPlayerARM)
            {
                _UsernameCanvas.gameObject.SetActive(true);
            }

#if UNITY_WEBGL || UNITY_EDITOR
               //_playerButtonPanel.gameObject.SetActive(true);
                //plButton.Myfunction();
            
#endif
            

        }
        else
        {
            // Check if subnetmask
            Debug.Log("please enter the correct ip address");
            OnErrorMessage();
            return;
        }           

    }

    private void SubmitUsername()
    {
        NullChecker nullChecker = new NullChecker();
        if (nullChecker.CheckEmptyText(_inputFieldUsername))
        {
            Debug.Log("check ip address = true");
            OnErrorMessage();
        }
        else
        {
            OnNameChanged?.Invoke(_inputFieldUsername.text);


            Debug.Log("check ip address = false");
        }
    }

    private void OnErrorMessage()
    {
        _textErrorMessage.gameObject.SetActive(true);
            
    }

}

