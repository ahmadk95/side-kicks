using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;
using UnityEngine;

namespace SideKicks.Scripts.Customization.Models
{
    public class Models
    {
    }

    [Serializable]
    public class RoomLibrary
    {
        public List<Room> rooms = new();

        public void SaveRoom(Room room)
        {
            RoomLibrary library;
            string jsonRoom = PlayerPrefs.GetString("rooms", null);
            if (jsonRoom.IsNullOrEmpty())
            {
                library = new RoomLibrary
                {
                    rooms = new List<Room>() { room }
                };
            }
            else
            {
                library = JsonUtility.FromJson<RoomLibrary>(jsonRoom);
                library.rooms.Add(room);
            }

            string jsonData = JsonUtility.ToJson(library, true);
            PlayerPrefs.SetString("rooms", jsonData);
        }
    }

    [Serializable]
    public class Room
    {
        public string roomName;
        public string door;
        public string wallFront;
        public string wallBack;
        public string wallLeft;
        public string wallRight;
        public string floor;
        public string ceiling;
        public string bed;
        public string tableLeft;
        public string cupboard;
        public string chair;
        public string tableRight;
        public string carpet;
        public string television;
        public string table;
        public string lamp;
        public string window;
        public string curtains;
        public string poster1;
        public string poster2;
        public bool isSelected = false;

        public void CreateRoom(string roomName,
            string door,
            string wallFront,
            string wallBack,
            string wallLeft,
            string wallRight,
            string floor,
            string ceiling,
            string bed,
            string table,
            string cupboard,
            string chair,
            string sideTable,
            string carpet,
            string television,
            string tvTable,
            string lamp,
            string window,
            string curtains,
            string poster1,
            string poster2)
        {
            this.roomName = roomName;
            this.door = door;
            this.wallFront = wallFront;
            this.wallBack = wallBack;
            this.wallLeft = wallLeft;
            this.wallRight = wallRight;
            this.floor = floor;
            this.ceiling = ceiling;
            this.bed = bed;
            this.tableLeft = table;
            this.cupboard = cupboard;
            this.chair = chair;
            this.tableRight = sideTable;
            this.carpet = carpet;
            this.television = television;
            this.table = tvTable;
            this.lamp = lamp;
            this.window = window;
            this.curtains = curtains;
            this.poster1 = poster1;
            this.poster2 = poster2;

        }
    }

    public class RoomShort
    {
        public string roomName;
        public bool isSelected;

        public RoomShort(string roomName, bool isSelected)
        {
            this.roomName = roomName;
            this.isSelected = isSelected;
        }
    }

    public class FurnitureShort
    {
        public Sprite sprite;
        public FurnitureType type;

        public FurnitureShort(Sprite sprite, FurnitureType type)
        {
            this.sprite = sprite;
            this.type = type;
        }
    }

}