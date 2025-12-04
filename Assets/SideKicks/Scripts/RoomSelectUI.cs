using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class RoomSelectUI : MonoBehaviour
{
    
    [Header("Room UI Elements (same order as buttons)")]
    [SerializeField] private Image[] roomImages;   // assign in Inspector
    [SerializeField] private Button[] roomButtons; // assign in Inspector

    [Header("Other UI")]
    [SerializeField] private Button selectButton;   // button to confirm selection
    [SerializeField] private GameObject panel;      // reference to this panel (or parent GameObject)

    [Header("Colors")]
    [SerializeField] private Color defaultColor = new Color(1f, 1f, 1f, 0.5f); // white + 50% opacity
    [SerializeField] private Color selectedColor = new Color(0.2f, 0.7f, 1f, 1f); // blue + full opacity

    private int currentIndex = 0;
    private const string PREF_KEY = "SelectedRoomIndex";

    private void OnEnable()
    {
        // Load saved selection (if any)
        if (PlayerPrefs.HasKey(PREF_KEY))
        {
            currentIndex = PlayerPrefs.GetInt(PREF_KEY);
        }
        else
        {
            currentIndex = 0; // default = first room
        }

        UpdateSelection(currentIndex);
    }

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);
        // Hook room button clicks
        for (int i = 0; i < roomButtons.Length; i++)
        {
            int index = i; // local copy for closure
            roomButtons[i].onClick.AddListener(() => OnRoomSelected(index));
        }

        // Hook select button
        if (selectButton != null)
            selectButton.onClick.AddListener(OnSelectConfirmed);
    }

    private void OnRoomSelected(int index)
    {
        if (index == currentIndex) return; // already selected
        UpdateSelection(index);
    }

    private void UpdateSelection(int newIndex)
    {
        // Reset all rooms to default color
        for (int i = 0; i < roomImages.Length; i++)
        {
            roomImages[i].color = defaultColor;
        }

        // Apply selected color
        roomImages[newIndex].color = selectedColor;

        // Remember current
        currentIndex = newIndex;

        Debug.Log($"Room {newIndex + 1} highlighted ✅");
    }

    private void OnSelectConfirmed()
    {
        // Save index in PlayerPrefs
        PlayerPrefs.SetInt(PREF_KEY, currentIndex);
        PlayerPrefs.Save();

        Debug.Log($"Room {currentIndex + 1} saved & panel closed ✅");

        // Hide panel
        if (panel != null)
            panel.SetActive(false);
    }
}


