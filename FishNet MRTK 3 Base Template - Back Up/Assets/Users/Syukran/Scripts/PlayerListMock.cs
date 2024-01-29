using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


namespace SEEL.InteriorDesign
{
    public class PlayerListMock : MonoBehaviour
    {
        public TMP_Dropdown playerListText;
        private List<string> playerNames = new List<string>();

        public void AddPlayer(string playerName)
        {
            if (!playerNames.Contains(playerName))
            {
                playerNames.Add(playerName);
                UpdatePlayerList();
            }
        }

        public void RemovePlayer(string playerName)
        {
            if (playerNames.Contains(playerName))
            {
                playerNames.Remove(playerName);
                UpdatePlayerList();
            }
        }

        private void UpdatePlayerList()
        {
            playerListText.ClearOptions(); // Clear existing options

            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

            foreach (string playerName in playerNames)
            {
                options.Add(new TMP_Dropdown.OptionData(playerName));
            }

            playerListText.AddOptions(options);
        }
    }
}

