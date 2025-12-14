using Microsoft.IdentityModel.Tokens;
using SideKicks.Scripts.Customization.Models;
using System.Collections.Generic;
using UnityEngine;

namespace SideKicks.Scripts.Customization
{
    public class RoomManager : MonoBehaviour
    {
        #region Singleton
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
        #endregion

        #region Room Transforms

        public string Name;
        public Transform Bed;
        public Transform Carpet;
        public Transform Ceiling;
        public Transform Chair;
        public Transform Cupboard;
        public Transform Curtains;
        public Transform Door;
        public Transform Floor;
        public Transform Lamp;
        public Transform Poster1;
        public Transform Poster2;
        public Transform Probe;
        public Transform Table;
        public Transform TableRight;
        public Transform TableLeft;
        public Transform Television;
        public Transform WallFront;
        public Transform WallBack;
        public Transform WallLeft;
        public Transform WallRight;
        public Transform Window;

        #endregion

        public readonly FurnitureType[] FurnitureTypes = new[]
        {
            FurnitureType.Bed,
            FurnitureType.Carpet,
            FurnitureType.Ceiling,
            FurnitureType.Chair,
            FurnitureType.Cupboard,
            FurnitureType.Curtains,
            FurnitureType.Door,
            FurnitureType.Floor,
            FurnitureType.Lamp,
            FurnitureType.TableRight,
            FurnitureType.TableLeft,
            FurnitureType.Television,
            FurnitureType.Table,
            FurnitureType.WallFront,
            FurnitureType.WallBack,
            FurnitureType.WallLeft,
            FurnitureType.WallRight,
            FurnitureType.Window
        };

        public GameObject RoomParent;
        public GameObject RoomCustomization;
        public GameObject BGPanel;

        public bool IsEditMode { get; set; } = false;
        public RoomLibrary RoomLibrary { get; private set; }
        public Room CurrentRoom { get; private set; }
        public CameraScreenshot CaptureRoom;
        public Dictionary<string, GameObject> RoomObjects = new();

        private void Start()
        {
            CaptureRoom = GetComponent<CameraScreenshot>();
        }

        public RoomLibrary LoadRooms()
        {
            var jsonRoom = PlayerPrefs.GetString("rooms", null);
            if (jsonRoom.IsNullOrEmpty()) return null;
            var roomLibrary = JsonUtility.FromJson<RoomLibrary>(jsonRoom);
            CurrentRoom = roomLibrary.rooms.Find(r => r.isSelected);
            return roomLibrary;
        }

        public void InitializeUI(bool editMode)
        {
            IsEditMode = editMode;
            RoomCustomization.SetActive(IsEditMode);
            BGPanel.SetActive(!IsEditMode);
        }

        public Room AddDefaultRoom()
        {
            Room room = new Room();
            room.CreateRoom(
                "Room1",
                "Door1",
                "WallFront1",
                "WallBack1",
                "WallLeft1",
                "WallRight1",
                "Floor1",
                "Ceiling1",
                "Bed1",
                "TableLeft1",
                "Cupboard1",
                "Chair1",
                "TableRight1",
                "Carpet1",
                "Television1",
                "Table1",
                "Lamp1",
                "Window1",
                "Curtains1",
                "Poster1",
                "Poster2"
            );
            AssignGameObjects(room);
            AddRoom(room);
            return room;
        }

        public void AddRoom(Room room)
        {
            if (RoomLibrary == null)
            {
                RoomLibrary = new RoomLibrary();
                RoomLibrary.rooms = new();
            }
            RoomLibrary.rooms.Add(room);
        }

        public void AssignGameObjects(Room room)
        {
            //RoomObjects.Add("");
        }

        private void SaveRoomThumbnail(string roomName)
        {

        }

        public void UpdateBed(string bedName)
        {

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
        TableRight,
        TableLeft,
        Television,
        Table,
        WallFront,
        WallBack,
        WallLeft,
        WallRight,
        Window
    }
}