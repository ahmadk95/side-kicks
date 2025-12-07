using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    public Transform PlacementPoint;
    public Transform PlacementPoint2;


    public void SetItem(GameObject item, bool isMain = true)
    {
        if (isMain)
        {
            item.transform.SetParent(PlacementPoint, false);
        }
        item.transform.SetParent(PlacementPoint2, false);
    }

}
