using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;
using SideKicks.Scripts.Customization.Models;
using UnityEngine;

namespace SideKicks.Scripts.Customization
{
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject); // Kill duplicates
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public GameObject RoomParent;
        #region Room Properties

        public string name;
        public GameObject door;
        public GameObject wallFront;
        public GameObject wallBack;
        public GameObject wallLeft;
        public GameObject wallRight;
        public GameObject floor;
        public GameObject ceiling;
        public GameObject bed;
        public GameObject table;
        public GameObject cupboard;
        public GameObject chair;
        public GameObject sideTable;
        public GameObject carpet;
        public GameObject television;
        public GameObject tvTable;
        public GameObject window;
        public GameObject curtains;
        public GameObject probe;
        public List<GameObject> lamps = new();
        public List<GameObject> posters = new();

        #endregion

        public GameObject RoomCustomization;
        public GameObject BGPanel;

        public bool IsEditMode { get; set; } = false;
        public Room CurrentRoom { get; private set; }

        public GameObject Bed1, Bed2, ItemPanel;
        
        
        private void Start()
        {
            // CurrentRoom = LoadRooms()?.rooms.Find(r => r.isSelected);
            // InitializeUI();
        }

        public RoomLibrary LoadRooms()
        {
            var jsonRoom = PlayerPrefs.GetString("rooms", null);
            if (jsonRoom.IsNullOrEmpty()) return null;
            var roomLibrary = JsonUtility.FromJson<RoomLibrary>(jsonRoom);
            return roomLibrary;
        }

        public void InitializeUI(bool editMode)
        {
            IsEditMode = editMode;
            RoomCustomization.SetActive(IsEditMode);
            BGPanel.SetActive(!IsEditMode);
        }
    }

    public enum FurnitureType
    {
        Bed,
        Carpet,
        Ceiling,
        Chair,
        Cupboard,
        Curtains,
        Door,
        Floor,
        Lamp,
        SideTable,
        Table,
        Television,
        TvTable,
        WallFront,
        WallBack,
        WallLeft,
        WallRight,
        Window
    }
}