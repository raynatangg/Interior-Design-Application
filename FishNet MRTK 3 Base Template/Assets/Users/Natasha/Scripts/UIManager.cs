using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SEEL.InteriorDesign
{
    public class UIManager : MonoBehaviour
    {       
        [SerializeField] private LoginMenuController _loginMenuController;

        /// <summary>
        /// This is a getter for login menu controller
        /// 
        /// </summary>
        public LoginMenuController LoginMenu => _loginMenuController;






    }
}
