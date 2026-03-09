using SideKicks.Scripts.Customization;
using System.Collections.Generic;
using UnityEngine;

public class FurnitureSlot : MonoBehaviour
{
    public FurnitureType slotType;
    public FurnitureSlotID slotID;

    GameObject currentFurniture;

    Dictionary<string, GameObject> cache = new();

    public void SetFurniture(FurnitureItem item)
    {
        if (currentFurniture != null)
            currentFurniture.SetActive(false);

        if (!cache.ContainsKey(item.ID))
        {
            GameObject obj = Instantiate(item.Prefab, transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
            cache[item.ID] = obj;
        }

        currentFurniture = cache[item.ID];
        currentFurniture.SetActive(true);
    }

    public string GetCurrentID()
    {
        foreach (var pair in cache)
        {
            if (pair.Value == currentFurniture)
                return pair.Key;
        }
        return "";
    }
}
