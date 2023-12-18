using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SEEL.InteriorDesign
{
    public class NullChecker
    {
        public bool CheckEmptyText(MRTKTMPInputField inputField)
        {
            if (string.IsNullOrEmpty(inputField.text))
                return true;
            return false;

        }      


    }
}
