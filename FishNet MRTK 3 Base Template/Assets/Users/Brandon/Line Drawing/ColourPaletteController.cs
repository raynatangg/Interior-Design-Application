//using System;
//using System.Collections.Generic;
//using UnityEngine;

//public class ColourPaletteController : MonoBehaviour
//{
//    [SerializeField] private GameObject currentlySelectedColourIcon;
//    [SerializeField] private List<ColourToggle> colourToggles = new List<ColourToggle>();
//    [SerializeField] private int defaultIndex;

//    public static ColourPaletteController Instance;
//    public static Action<Color> OnColourUpdated;
    
//    private int currentColourToggleIndex = -1;


//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(gameObject);
//    }

//    public void Initialise()
//    {
//        SelectColourToggleIndex(defaultIndex);
//    }

//    public void ToggleDrawingEnabled(bool drawToggled)
//    {
//        if (drawToggled)
//        {
//            bool drawingEnabled = currentColourToggleIndex != -1;

//            LineDrawTest.Instance.DrawingEnabled = drawingEnabled;
//            currentlySelectedColourIcon.SetActive(drawingEnabled);
//        }
//        else
//        { 
//            LineDrawTest.Instance.DrawingEnabled = false; 
//        }
//    }

//    public void SelectColourToggleIndex(int colourToggleIndex)
//    {
//        if (colourToggleIndex < 0 || colourToggleIndex >= colourToggles.Count)
//        {
//            LineDrawTest.Instance.DrawingEnabled = false;
//            currentlySelectedColourIcon.SetActive(false);
//            return;
//        }

//        LineDrawTest.Instance.DrawingEnabled = true;
//        currentlySelectedColourIcon.SetActive(true);

//        currentColourToggleIndex = colourToggleIndex;

//        for (int i = 0; i < colourToggles.Count; i++)
//        {
//            bool isSelectedColour = i == currentColourToggleIndex;

//            if (isSelectedColour)
//            {
//                LineDrawTest.Instance.SetLineColour(colourToggles[i].Colour);
//                //currentlySelectedColourIcon.transform.position = colourToggles[i].ButtonToggle.transform.position;
//            }
              
//            //colourToggles[i].ButtonToggle.ForceToggle(isSelectedColour);
//        }

//        OnColourUpdated?.Invoke(colourToggles[currentColourToggleIndex].Colour);
//    }
//}

//[System.Serializable]
//public class ColourToggle
//{
//    public string Name;
//    //public ForceInteractableToggle ButtonToggle;
//    public Color Colour;
//}
