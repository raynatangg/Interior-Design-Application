using MixedReality.Toolkit.UX;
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
        [SerializeField] private TextMeshProUGUI _textErrorMessage;

        [SerializeField] private Button _submitIPAddress;
        [SerializeField] private Button _submitUsername;

        private void Start()
        {
            _submitIPAddress.onClick.AddListener(ConnectToServer);
            _submitUsername.onClick.AddListener(SubmitUsername);
            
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
                int index = Random.Range(0, 10);
                string username = _inputFieldUsername.text;

                _inputFieldUsername.text = username + " " + index;

                Debug.Log("check ip address = false");
            }
        }

        private void OnErrorMessage()
        {
            _textErrorMessage.gameObject.SetActive(true);
        }




    }
}
