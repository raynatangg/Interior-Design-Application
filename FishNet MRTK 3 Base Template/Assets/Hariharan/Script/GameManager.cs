using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public Color color;
    public string tag;

    private void Start()
    {
        SpawningObjects.Instance.Spawn(Object.Table, color, tag);

    }
}
