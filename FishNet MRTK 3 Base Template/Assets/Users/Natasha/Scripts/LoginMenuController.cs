using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SEEL.InteriorDesign
{
    public class LoginMenuController : MonoBehaviour
    {
        [SerializeField] private MRTKTMPInputField _inputFieldIPAddress;
        [SerializeField] private MRTKTMPInputField _inputFieldUsername;
        [SerializeField] private Canvas _textErrorMessage;
        //[SerializeField] private TextMeshProUGUI _textErrorMessage;

        //[SerializeField] private PressableButton _submitIPAddress;
        //[SerializeField] private PressableButton _submitUsername;

        private Action _submitIPAddress;
        

        private void Start()
        {
            _submitIPAddress.Invoke();
            //_submitIPAddress.OnClicked.AddListener(ConnectToServer);
            //_submitUsername.OnClicked.AddListener(SubmitUsername);
            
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
                Debug.Log("check ip address = true");
                OnErrorMessage();
            }
            else
            {
                Debug.Log("check ip address = false");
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
