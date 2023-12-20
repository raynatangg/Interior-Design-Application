using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SEEL.InteriorDesign
{
    public class LoginMenuController : SingletonNetworkBehaviour<LoginMenuController>
    {
        [SerializeField] private MRTKTMPInputField _inputFieldIPAddress;
        [SerializeField] private MRTKTMPInputField _inputFieldUsername;
        [SerializeField] private Canvas _textErrorMessage;
        [SerializeField] private Canvas _IPAddressCanvas;
        [SerializeField] private Canvas _UsernameCanvas;
        

        [SerializeField] private PressableButton _submitIPAddress;
        [SerializeField] private PressableButton _submitUsername;

        //[RegularExperssion(@ "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1 - 9][0 - 9] | 1[0 - 9]{2}|2[0-4][0-9]|25[0-5])$")]

        //public string IPAddress
        //{
        //    get;
        //    set;
        //}



        private void Start()
        {
            _submitIPAddress.OnClicked.AddListener(ConnectToServer);
            _submitUsername.OnClicked.AddListener(SubmitUsername);
            
        }

        /// <summary>
        /// Submit IP Address
        /// 
        /// </summary>
        private void ConnectToServer()
        {
            NullChecker nullChecker = new NullChecker();
            if (nullChecker.CheckEmptyText(_inputFieldIPAddress))
            {
                Debug.Log("inputfield is null");
                OnErrorMessage();
            }
            string[] splitValues = _inputFieldIPAddress.text.Split('.');
            if (splitValues.Length != 4)
            {
                Debug.Log("please enter the correct ip address");
                OnErrorMessage();
            }

            byte tempForParsing;

            if(splitValues.All(r => byte.TryParse(r, out tempForParsing)))
            {
                Debug.Log("Correct pattern ip address");
                APIConnection.Instance.OnLogin(_inputFieldIPAddress.text);
                _IPAddressCanvas.gameObject.SetActive(false);
                _UsernameCanvas.gameObject.SetActive(true);

            }
            else
            {
                //check if subnetmask
                Debug.Log("please enter the correct ip address");
                OnErrorMessage();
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
                PlayerNameTracker.SetName(_inputFieldUsername.text, base.Owner);
                //int index = Random.Range(0, 10);
                //string username = _inputFieldUsername.text;

                //_inputFieldUsername.text = username + " " + index;

                Debug.Log("check ip address = false");
            }
        }

        private void OnErrorMessage()
        {
            _textErrorMessage.gameObject.SetActive(true);

        }

    }
}
