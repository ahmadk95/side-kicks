using Microsoft.IdentityModel.Tokens;
using SideKicks.Scripts.Customization.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Vuplex.WebView;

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

            slotLookup = slots.ToDictionary(s => s.slotID);
        }
        #endregion

        public readonly List<FurnitureType> FurnitureTypes = new()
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
        public Room CurrentRoom { get; set; }
        public CameraScreenshot CaptureRoom;
        public UIManager UIManager;
        public GameEntryPoint GameEntryPoint;
        public Dictionary<FurnitureType, GameObject> RoomObjects = new();
        public Dictionary<FurnitureType, GameObject> OldObjects = new();
        public Dictionary<FurnitureType, GameObject> NewObjects = new();


        private void Start()
        {
            CaptureRoom = GetComponent<CameraScreenshot>();
            LoadRooms();
        }

        public RoomLibrary LoadRooms()
        {
            var jsonRoom = PlayerPrefs.GetString("rooms", null);
            if (jsonRoom.IsNullOrEmpty()) return null;
            RoomLibrary = JsonUtility.FromJson<RoomLibrary>(jsonRoom);
            CurrentRoom = RoomLibrary.rooms.Find(r => r.isSelected);
            return RoomLibrary;
        }

        public void InitializeUI(bool editMode)
        {
            IsEditMode = editMode;
            RoomCustomization.SetActive(IsEditMode);
            BGPanel.SetActive(!IsEditMode);

            //ClearRoom();

            AssignGameObjects(AddDefaultRoom());
        }

        public void UpdateSelectedRoom(string roomName)
        {
            RoomLibrary.rooms.ForEach(r =>
            {
                r.isSelected = false;
            });

            CurrentRoom = RoomLibrary.rooms.Find(r => r.roomName.Equals(roomName));
            CurrentRoom.isSelected = true;

            string json = JsonUtility.ToJson(RoomLibrary);

            PlayerPrefs.SetString("rooms", json);
            PlayerPrefs.Save();
        }

        public void ClearRoom()
        {
            DestryRoomObject(FurnitureType.Bed);
            DestryRoomObject(FurnitureType.Chair);
            DestryRoomObject(FurnitureType.TableLeft);
            DestryRoomObject(FurnitureType.TableRight);
            DestryRoomObject(FurnitureType.Carpet);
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

            CurrentRoom = room;
            //CurrentRoom.isSelected = true;

            //SpawnRoomFurniture();

            return room;
        }

        public Room AddRoom(string roomName)
        {
            string door = NewObjects.ContainsKey(FurnitureType.Bed) ? NewObjects[FurnitureType.Bed].name : "Door1";
            string wallFront = NewObjects.ContainsKey(FurnitureType.Chair) ? NewObjects[FurnitureType.Chair].name : "WallFront1";
            string wallBack = NewObjects.ContainsKey(FurnitureType.Carpet) ? NewObjects[FurnitureType.Carpet].name : "WallBack1";
            string wallLeft = NewObjects.ContainsKey(FurnitureType.TableLeft) ? NewObjects[FurnitureType.TableLeft].name : "WallLeft1";
            string wallRight = NewObjects.ContainsKey(FurnitureType.TableRight) ? NewObjects[FurnitureType.TableRight].name : "WallRight1";
            string floor = NewObjects.ContainsKey(FurnitureType.Bed) ? NewObjects[FurnitureType.Bed].name : "Floor1";
            string ceiling = NewObjects.ContainsKey(FurnitureType.Chair) ? NewObjects[FurnitureType.Chair].name : "Ceiling1";
            string bed = NewObjects.ContainsKey(FurnitureType.Bed) ? NewObjects[FurnitureType.Bed].name : "Bed1";
            string tableLeft = NewObjects.ContainsKey(FurnitureType.TableLeft) ? NewObjects[FurnitureType.TableLeft].name : "TableLeft1";
            string cupboard = NewObjects.ContainsKey(FurnitureType.Carpet) ? NewObjects[FurnitureType.Carpet].name : "Cupboard1";
            string chair = NewObjects.ContainsKey(FurnitureType.Chair) ? NewObjects[FurnitureType.Chair].name : "Chair1";
            string tableRight = NewObjects.ContainsKey(FurnitureType.TableRight) ? NewObjects[FurnitureType.TableRight].name : "TableRight1";
            string carpet = NewObjects.ContainsKey(FurnitureType.Carpet) ? NewObjects[FurnitureType.Carpet].name : "Carpet1";
            string television = NewObjects.ContainsKey(FurnitureType.TableLeft) ? NewObjects[FurnitureType.TableLeft].name : "Television1";
            string table = NewObjects.ContainsKey(FurnitureType.TableRight) ? NewObjects[FurnitureType.TableRight].name : "Table1";
            string lamp = NewObjects.ContainsKey(FurnitureType.Bed) ? NewObjects[FurnitureType.Bed].name : "Lamp1";
            string window = NewObjects.ContainsKey(FurnitureType.Chair) ? NewObjects[FurnitureType.Chair].name : "Window1";
            string curtains = NewObjects.ContainsKey(FurnitureType.Carpet) ? NewObjects[FurnitureType.Carpet].name : "Curtains1";
            string poster1 = NewObjects.ContainsKey(FurnitureType.TableLeft) ? NewObjects[FurnitureType.TableLeft].name : "Poster1";
            string poster2 = NewObjects.ContainsKey(FurnitureType.TableRight) ? NewObjects[FurnitureType.TableRight].name : "Poster2";

            Room room = new Room();
            room.CreateRoom(
                roomName,
                door,
                wallFront,
                wallBack,
                wallLeft,
                wallRight,
                floor,
                ceiling,
                bed,
                tableLeft,
                cupboard,
                chair,
                tableRight,
                carpet,
                television,
                table,
                lamp,
                window,
                curtains,
                poster1,
                poster2
            );
            if (RoomLibrary == null)
            {
                RoomLibrary = new RoomLibrary();
                RoomLibrary.rooms = new();
            }
            room.isSelected = true;

            CurrentRoom.isSelected = false;
            CurrentRoom = room;
            RoomLibrary.rooms.Add(room);

            return room;
        }

        public void AssignGameObjects(Room room)
        {
            FurnitureTypes.ForEach(ft =>
            {
                GameObject obj = GameObject.Find(ft.ToString() + "1");
                AddRoomObject(ft, obj);
            });
        }

        private void AddRoomObject(FurnitureType type, GameObject obj)
        {
            if (RoomObjects.ContainsKey(type))
            {
                RoomObjects[type] = obj;
            }
            else
            {
                RoomObjects.Add(type, obj);
            }
        }

        public void SpawnRoom()
        {
            if (RoomLibrary == null || RoomLibrary.rooms.Count <= 0 || CurrentRoom == null) return;

            UIManager.OnPlayPressed();
            GameEntryPoint.PlayGame();

            ClearRoom();
            SpawnRoomFurniture();
        }

        private void DestryRoomObject(FurnitureType type)
        {
            if (RoomObjects.ContainsKey(type))
            {
                DestroyImmediate(RoomObjects[type]);
            }
        }

        private void SpawnRoomFurniture()
        {
            GameObject bed = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Bed}/{CurrentRoom.bed}");
            GameObject chair = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Chair}/{CurrentRoom.chair}");
            GameObject tableLeft = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.TableLeft}/{CurrentRoom.tableLeft}");
            GameObject tableRight = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.TableRight}/{CurrentRoom.tableRight}");
            GameObject carpet = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Carpet}/{CurrentRoom.carpet}");

            //SpawnFurniture(bed, FurnitureType.Bed);
            //SpawnFurniture(chair, FurnitureType.Chair);
            //SpawnFurniture(tableLeft, FurnitureType.TableLeft);
            //SpawnFurniture(tableRight, FurnitureType.TableRight);
            //SpawnFurniture(carpet, FurnitureType.Carpet);
        }



        /*private void UpdateFurniture()
        {

            GameObject bed = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Bed}/{CurrentRoom.bed}");
            GameObject chair = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Chair}/{CurrentRoom.chair}");
            GameObject tableLeft = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.TableLeft}/{CurrentRoom.tableLeft}");
            GameObject tableRight = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.TableRight}/{CurrentRoom.tableRight}");
            GameObject carpet = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{FurnitureType.Carpet}/{CurrentRoom.carpet}");

            SpawnFurniture(bed, FurnitureType.Bed);
            SpawnFurniture(chair, FurnitureType.Chair);
            SpawnFurniture(tableLeft, FurnitureType.TableLeft);
            SpawnFurniture(tableRight, FurnitureType.TableRight);
            SpawnFurniture(carpet, FurnitureType.Carpet);
        }


        public void AddOldObject(FurnitureType name)
        {
            if (!OldObjects.ContainsKey(name))
            {
                OldObjects.Add(name, RoomObjects[name]);
            }
            RoomObjects[name].SetActive(false);
        }

        public void AddNewObject(GameObject obj, FurnitureType type)
        {
            if (NewObjects.ContainsKey(type) && NewObjects[type].name != obj.name)
            {
                NewObjects[type] = SpawnFurniture(obj, type);
            }
            else if (!NewObjects.ContainsKey(type))
            {
                NewObjects.Add(type, SpawnFurniture(obj, type));
            }
        }*/

        /*private GameObject SpawnFurniture(GameObject obj, FurnitureType type)
        {
            GameObject cache = GameObject.Find(obj.name);
            GameObject newObj, newObj2;
            switch (type)
            {
                case FurnitureType.Bed:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Bed.localPosition;
                        newObj.transform.localRotation = Bed.localRotation;
                        newObj.transform.localScale = Bed.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Chair:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Chair.localPosition;
                        newObj.transform.localRotation = Chair.localRotation;
                        newObj.transform.localScale = Chair.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.TableLeft:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = TableLeft.localPosition;
                        newObj.transform.localRotation = TableLeft.localRotation;
                        newObj.transform.localScale = TableLeft.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.TableRight:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = TableRight.localPosition;
                        newObj.transform.localRotation = TableRight.localRotation;
                        newObj.transform.localScale = TableRight.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Carpet:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Carpet.localPosition;
                        newObj.transform.localRotation = Carpet.localRotation;
                        newObj.transform.localScale = Carpet.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Door:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Door.localPosition;
                        newObj.transform.localRotation = Door.localRotation;
                        newObj.transform.localScale = Door.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Floor:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Floor.localPosition;
                        newObj.transform.localRotation = Floor.localRotation;
                        newObj.transform.localScale = Floor.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.WallFront:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = WallFront.localPosition;
                        newObj.transform.localRotation = WallFront.localRotation;
                        newObj.transform.localScale = WallFront.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.WallBack:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = WallBack.localPosition;
                        newObj.transform.localRotation = WallBack.localRotation;
                        newObj.transform.localScale = WallBack.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.WallLeft:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = WallLeft.localPosition;
                        newObj.transform.localRotation = WallLeft.localRotation;
                        newObj.transform.localScale = WallLeft.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.WallRight:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = WallRight.localPosition;
                        newObj.transform.localRotation = WallRight.localRotation;
                        newObj.transform.localScale = WallRight.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Cupboard:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Cupboard.localPosition;
                        newObj.transform.localRotation = Cupboard.localRotation;
                        newObj.transform.localScale = Cupboard.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Table:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Table.localPosition;
                        newObj.transform.localRotation = Table.localRotation;
                        newObj.transform.localScale = Table.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Television:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Television.localPosition;
                        newObj.transform.localRotation = Television.localRotation;
                        newObj.transform.localScale = Television.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Curtains:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Curtains.localPosition;
                        newObj.transform.localRotation = Curtains.localRotation;
                        newObj.transform.localScale = Curtains.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Window:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Window.localPosition;
                        newObj.transform.localRotation = Window.localRotation;
                        newObj.transform.localScale = Window.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Lamp:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Lamp1.localPosition;
                        newObj.transform.localRotation = Lamp1.localRotation;
                        newObj.transform.localScale = Lamp1.localScale;
                        newObj.SetActive(true);

                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Lamp2.localPosition;
                        newObj.transform.localRotation = Lamp2.localRotation;
                        newObj.transform.localScale = Lamp2.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                case FurnitureType.Ceiling:
                    if (cache == null)
                    {
                        newObj = Instantiate(obj, RoomParent.transform);
                        newObj.name = obj.name;
                        newObj.transform.localPosition = Ceiling.localPosition;
                        newObj.transform.localRotation = Ceiling.localRotation;
                        newObj.transform.localScale = Ceiling.localScale;
                        newObj.SetActive(true);
                    }
                    else
                    {
                        newObj = cache;
                    }
                    AddRoomObject(type, newObj);
                    return newObj;

                default:
                    return null;
            }

        }*/

        public bool TryGetFurnitureType(string value, out FurnitureType furnitureType)
        {
            return Enum.TryParse(value, ignoreCase: true, out furnitureType);
        }

        public CanvasWebViewPrefab webViewPrefab;
        public GameObject webView;
        public void OpenURL()
        {
            OpenWebView();
        }

        async void OpenWebView()
        {
            webView.SetActive(true);
            webViewPrefab.gameObject.SetActive(true);

            string url = "https://sidekickstv.vercel.app/tv";

            webViewPrefab.InitialUrl = url;

            await webViewPrefab.WaitUntilInitialized();
            webViewPrefab.WebView.LoadUrl(url);
        }

        //---------------------------------------------------------------------------

        public FurnitureDatabase database;
        public List<FurnitureSlot> slots;

        Dictionary<FurnitureSlotID, FurnitureSlot> slotLookup;

        public void ApplyFurniture(FurnitureSlotID slotID, string itemID)
        {
            var item = database.GetItem(itemID);
            if (item == null) return;

            var slot = slotLookup[slotID];

            if (!IsCompatible(slotID, item.Type)) return;

            slot.SetFurniture(item);
        }

        bool IsCompatible(FurnitureSlotID slotID, FurnitureType type)
        {
            return slotID switch
            {
                FurnitureSlotID.Lamp1 or FurnitureSlotID.Lamp2
                    => type == FurnitureType.Lamp,

                FurnitureSlotID.Poster1 or FurnitureSlotID.Poster2
                    => type == FurnitureType.Poster,

                _ => (FurnitureType)slotID == type
            };
        }

        public Dictionary<FurnitureType, string> GetRoomState()
        {
            Dictionary<FurnitureType, string> state = new();

            foreach (var slot in slots)
                state[slot.slotType] = slot.GetCurrentID();

            return state;
        }

        public void LoadRoomState(Dictionary<FurnitureSlotID, string> state)
        {
            foreach (var pair in state)
                ApplyFurniture(pair.Key, pair.Value);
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
        Window,
        Probe,
        Poster
    }

    public enum FurnitureSlotID
    {
        Bed,
        Carpet,
        Ceiling,
        Chair,
        Cupboard,
        Curtains,
        Door,
        Floor,
        Lamp1,
        Lamp2,
        TableRight,
        TableLeft,
        Television,
        Table,
        WallFront,
        WallBack,
        WallLeft,
        WallRight,
        Window,
        Probe,
        Poster1,
        Poster2
    }

}