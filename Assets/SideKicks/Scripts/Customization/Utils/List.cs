using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class List : MonoBehaviour
{
    public Icon Prefab;
    protected IEnumerable items;
    protected object classRef;
    [Space]
    public UnityEvent OnRefresh;


    [Header("Loading Icon Before Item Population")]
    public GameObject LoadingIconPrefab;
    public Transform LoadingIconParent;
    public Vector3 positionOffset;
    private GameObject loadingIcon;
    private bool contentLoaded = false;

    [HideInInspector]
    protected Icon instantiatedPrefab;

    public virtual void OnEnable()
    {
        if (!contentLoaded)
        {
            Clear();
            if (LoadingIconPrefab)
            {
                loadingIcon = Instantiate(LoadingIconPrefab, LoadingIconParent ?? this.transform);
                loadingIcon.transform.localPosition += positionOffset;
            }
        }
    }

    public virtual void Refresh()
    {
        Clear();
        
        if (Items != null)
        {
            
            //            instantiatedPrefab = Instantiate(Prefab) as Icon;
            foreach (object item in Items)
            {
                Icon icon = FRAG.Utils.ObjectPool.Spawn<Icon>(Prefab,transform);
                icon.transform.SetParent(transform, false);
                icon.transform.localScale = Prefab.transform.localScale;
                icon.ClassReference = classRef;
                icon.Data = item;
                //Icon icon = Instantiate(Prefab) as Icon;
                //icon.transform.SetParent(transform, false);
                //icon.Data = item;
            }
//            Destroy(instantiatedPrefab);
        }
        DestroyLoadingIcon();

        // Invoke The OnRefresh Event
        OnRefresh.Invoke();
    }

    public void DestroyLoadingIcon()
    {
        if (loadingIcon)
            Destroy(loadingIcon);
    }

    public virtual void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
        //DestroyLoadingIcon();
    }

    public virtual Icon FirstIcon()
    {
        return GetComponentInChildren<Icon>();
    }

    public virtual Icon[] Icons()
    {
        return GetComponentsInChildren<Icon>();
    }

    public virtual T FirstIcon<T>()
    {
        return GetComponentInChildren<T>();
    }

    public virtual T[] Icons<T>(bool value = false)
    {
        return GetComponentsInChildren<T>(value);
    }

    public virtual bool IsValid(int i)
    {
        return i >= 0 && i < Count;
    }

    public virtual int IndexOf(Icon icon)
    {
        Icon found = transform.GetComponentsInChildren<Icon>(true).FirstOrDefault(i => i == icon);
        if (found != null)
            return found.transform.GetSiblingIndex();
        return -1;
    }

    public void SetReference(object _reference)
    {
        classRef = _reference;
    }

    public virtual Icon this[int index]
    {
        get
        {
            if (IsValid(index))
            {
                Transform child = transform.GetChild(index);
                if (child != null)
                    return child.GetComponent<Icon>();
            }
            return null;
        }
    }

    public virtual int Count
    {
        get
        {
            return transform.childCount;
        }
    }

    public virtual IEnumerable Items
    {
        get
        {
            return items;
        }
        set
        {
            contentLoaded = true;
            items = value;
            Refresh();
        }
    }
}