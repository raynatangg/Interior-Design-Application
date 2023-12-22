using UnityEngine;

[CreateAssetMenu(fileName = "Model", menuName ="Model/model")]
public class Model_SO : ScriptableObject
{
    public GameObject prefabModel;
    //public string name;
    public Object obj;
    public ObjectType objType;
    public Sprite sprite;
    public string color;
    public string tag;
    
}
public enum ObjectType
{
    Ceiling,
    Floor,
    Wall 
}
public enum Object
{
    Chair,
    Sofa,
    Table,
    Photo,
    C_Fan,
    Lamp
    
}
