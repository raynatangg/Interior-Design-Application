using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SEEL.InteriorDesign
{
    public class MonitorUI : MonoBehaviour
    {
        public Button quitButton;
        public GameObject settingsPanel;
        public GameObject UIPanel;

        void Start()
        {
            quitButton.onClick.AddListener(QuitGame);
        }

        public void Setting()
        {
                if (settingsPanel != null)
                {
                    settingsPanel.SetActive(true);
                    UIPanel.SetActive(false);
                }
                else
                {
                    Debug.LogError("Settings panel reference is not set!");
                }
        }

        public void Unsetting()
        {
            if (UIPanel != null)
            {
                settingsPanel.SetActive(false);
                UIPanel.SetActive(true);
            }
            else
            {
                Debug.LogError("Settings panel reference is not set!");
            }
        }



        void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

    }
}