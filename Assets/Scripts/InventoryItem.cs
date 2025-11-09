
using UnityEngine;

public class InventoryItem : MonoBehaviour
{
    public int ID;
    public string Name;
    public int Value;

    public InventoryItem(int id, string name, int value)
    {
        ID = id;
        Name = name;
        Value = value;
    }
    
    //return string instead of object
    public override string ToString()
    {
        return $"ID: {ID}, Name: {Name}, Value: {Value}";
    }
}
