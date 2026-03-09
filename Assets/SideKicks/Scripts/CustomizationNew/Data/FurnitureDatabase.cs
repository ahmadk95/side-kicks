using SideKicks.Scripts.Customization;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FurnitureDatabase : MonoBehaviour
{
    public List<FurnitureItem> items;

    Dictionary<string, FurnitureItem> lookup;

    void Awake()
    {
        lookup = items.ToDictionary(i => i.ID);
    }

    public FurnitureItem GetItem(string id)
    {
        return lookup.ContainsKey(id) ? lookup[id] : null;
    }

    public List<FurnitureItem> GetItemsByType(FurnitureType type)
    {
        return items.Where(i => i.Type == type).ToList();
    }
}
