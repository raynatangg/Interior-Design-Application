using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FishNet.Managing;

public class PlayerButton : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform buttonContainer;
    private int playerCount = 0;

    void Start()
    {
         if (buttonContainer == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();

            if (canvas != null)
            {
                buttonContainer = canvas.transform;
            }
            else
            {
                Debug.LogError("Canvas not found. Make sure you have a canvas in your scene.");
            }
        }
    }

    public void PlayerJoin()
    {
        GameObject newButton = Instantiate(buttonPrefab, buttonContainer);
        newButton.GetComponentInChildren<TextMeshProUGUI>().text = "Player " + (playerCount + 1);
        playerCount++;
    }
}
