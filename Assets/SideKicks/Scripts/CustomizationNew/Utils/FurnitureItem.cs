using SideKicks.Scripts.Customization;
using UnityEngine;

[CreateAssetMenu(menuName = "Room/Furniture Item")]
public class FurnitureItem : ScriptableObject
{
    public string ID;                 // unique string for saving
    public FurnitureType Type;        // which slot it belongs to
    public FurnitureSlotID SlotID;        // which slot ID it belongs to
    public GameObject Prefab;         // object
    public Sprite Icon;               // for UI
}
