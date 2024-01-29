using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet;
using TMPro;

public class RoomLabel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI roomLabel;
    void Start()
    {
        roomLabel.text = "Room " + ((InstanceFinder.TransportManager.Transport.GetPort() - 7770) + 1);
    }
}
