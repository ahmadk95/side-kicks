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
        public string table;
        public string cupboard;
        public string chair;
        public string sideTable;
        public string carpet;
        public string television;
        public string tvTable;
        public string lamps;
        public string window;
        public string curtains;
        public bool isSelected = false;

        public Room CreateRoom(string roomName,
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
            string lamps,
            string window,
            string curtains)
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
            this.table = table;
            this.cupboard = cupboard;
            this.chair = chair;
            this.sideTable = sideTable;
            this.carpet = carpet;
            this.television = television;
            this.tvTable = tvTable;
            this.lamps = lamps;
            this.window = window;
            this.curtains = curtains;

            return this;
        }
    }

    public class RoomShort
    {
        public string roomName;

        public RoomShort(string roomName)
        {
            this.roomName = roomName;
        }
    }
}