using System;
using UnityEngine;


[CreateAssetMenu(fileName = "Model", menuName ="Model/model")]
[SerializeField]
public class Model_SO : ScriptableObject
{
    public GameObject prefabModel;
    public string objName;
    public SpawnObjIndex obj;
    public ObjectType objType;
   // public Sprite objSprite;
    public Color color;
    public string tag;
    
}

public enum ObjectType
{
    Ceiling,
    Floor,
    Wall 
}
//public enum Object
//{
//    Chair,
//    Sofa,
//    Table,
//    Photo,
//    C_Fan,
//    Window

//}
