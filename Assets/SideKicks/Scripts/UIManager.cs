using SideKicks.Scripts.Customization;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PetStatusService status;
    [SerializeField] private StatusBar hungerBar;
    [SerializeField] private StatusBar energyBar;
    [SerializeField] private StatusBar happinessBar;
    [SerializeField] private StatusBar cleanlinessBar;

    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);   // Kill duplicates
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        status.OnStatsChanged += UpdateBars;
        UpdateBars(status.Hunger, status.Energy, status.Happiness, status.Cleanliness);
    }

    private void OnDisable()
    {
        status.OnStatsChanged -= UpdateBars;
    }

    private void UpdateBars(float hunger, float energy, float happiness, float cleanliness)
    {
        hungerBar.SetValue(hunger, status.GetComponent<PetStatusService>().config.maxStat);
        energyBar.SetValue(energy, status.GetComponent<PetStatusService>().config.maxStat);
        happinessBar.SetValue(happiness, status.GetComponent<PetStatusService>().config.maxStat);
        cleanlinessBar.SetValue(cleanliness, status.GetComponent<PetStatusService>().config.maxStat);
    }

    [Header("Assign the UI Image (will change alpha)")]
    public Image targetImage;

    [System.Serializable]
    public class GameObjectArray
    {
        public string arrayName;        // optional label to identify in inspector
        public GameObject[] objects;
    }

    [FormerlySerializedAs("gameObjectArrays")]
    [Header("One or more GameObject arrays (each holds multiple objects)")]
    public GameObjectArray[] gameObjectArraysDisabled;
    [FormerlySerializedAs("gameObjectArrays")]
    [Header("One or more GameObject arrays (each holds multiple objects)")]
    public GameObjectArray[] gameObjectArraysEnabled;
    // --- Public API for UI Buttons ---
    // Hook Play button to this
    public void OnPlayPressed()
    {
        if (RoomManager.Instance.RoomLibrary.rooms.Count <= 0) return;

        SetImageAlpha(0f);
        SetAllArraysActive(false);
        SetAllArraysActiveEnabled(true);
    }

    // Hook Exit button to this
    public void OnExitPressed()
    {
        SetImageAlpha(1f);
        SetAllArraysActive(true);
        SetAllArraysActiveEnabled(false);
    }

    // --- Helpers ---
    private void SetImageAlpha(float alpha)
    {
        if (targetImage == null)
        {
            Debug.LogWarning("[PlayExitController] targetImage is not assigned.");
            return;
        }

        Color c = targetImage.color;
        c.a = Mathf.Clamp01(alpha);
        targetImage.color = c;
    }

    private void SetAllArraysActive(bool active)
    {
        if (gameObjectArraysDisabled == null || gameObjectArraysDisabled.Length == 0)
        {
            // nothing assigned - no problem, just return
            return;
        }

        for (int i = 0; i < gameObjectArraysDisabled.Length; i++)
        {
            GameObject[] arr = gameObjectArraysDisabled[i].objects;
            if (arr == null) continue;

            for (int j = 0; j < arr.Length; j++)
            {
                GameObject go = arr[j];
                if (go == null) continue;
                go.SetActive(active);
            }
        }
    }


    private void SetAllArraysActiveEnabled(bool active)
    {
        if (gameObjectArraysEnabled == null || gameObjectArraysEnabled.Length == 0)
        {
            // nothing assigned - no problem, just return
            return;
        }

        for (int i = 0; i < gameObjectArraysEnabled.Length; i++)
        {
            GameObject[] arr = gameObjectArraysEnabled[i].objects;
            if (arr == null) continue;

            for (int j = 0; j < arr.Length; j++)
            {
                GameObject go = arr[j];
                if (go == null) continue;
                go.SetActive(active);
            }
        }
    }
}
