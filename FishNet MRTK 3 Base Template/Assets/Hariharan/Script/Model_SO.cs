using UnityEngine;

[CreateAssetMenu(fileName = "Model", menuName ="Model/model")]
public class Model_SO : ScriptableObject
{
    public GameObject objModel;
    //public string name;
    public Object obj;
    public TypeOfObj type;
    public Sprite sprite;
    public string color;
    public string tag;
    
}
public enum TypeOfObj
{
    Ceiling,
    Floor,
    Wall 
}
public enum Object
{
    Chair,
    Sofa,
    Table
    
}
