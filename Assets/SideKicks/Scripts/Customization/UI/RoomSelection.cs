using System.Collections;
using System.Collections.Generic;
using SideKicks.Scripts.Customization.Models;
using UnityEngine;

namespace SideKicks.Scripts.Customization.UI
{
    public class RoomSelection : MonoBehaviour
    {
        private List<RoomShort> _roomNames = new();
        public List AvailableRooms;
        
        void Start()
        {
            // LoadRooms();
        }

        private void LoadRooms()
        {
            _roomNames.Clear();
            var roomLibrary = RoomManager.Instance.LoadRooms();
            if (roomLibrary != null && roomLibrary.rooms.Count > 0)
            {
                foreach (var room in roomLibrary.rooms)
                {
                    _roomNames.Add(new RoomShort(room.roomName));
                }
            }
            
            _roomNames.Add(new RoomShort("null")); // Adding last with null to show + button
            AvailableRooms.Items = _roomNames as IEnumerable;
        }
    }
}