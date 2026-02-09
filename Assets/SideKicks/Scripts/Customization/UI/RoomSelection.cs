using SideKicks.Scripts.Customization.Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class RoomSelection : MonoBehaviour
    {
        private List<RoomShort> _roomNames = new();
        public List AvailableRooms;
        public GameObject Panel;
        public Button SelectButton;

        void OnEnable()
        {
            AddListeners();
            LoadRooms();
        }

        private void AddListeners()
        {
            SelectButton.onClick.AddListener(OnSelectConfirmed);
        }

        private void LoadRooms()
        {
            _roomNames.Clear();
            var roomLibrary = RoomManager.Instance.RoomLibrary;
            if (roomLibrary != null && roomLibrary.rooms.Count > 0)
            {
                foreach (var room in roomLibrary.rooms)
                {
                    _roomNames.Add(new RoomShort(room.roomName, room.isSelected));
                }
            }

            _roomNames.Add(new RoomShort("null", false)); // Adding last with null to show + button

            AvailableRooms.SetReference(this);
            AvailableRooms.Items = _roomNames as IEnumerable;
        }

        public void OnSelectConfirmed()
        {
            //PlayerPrefs.SetInt(PREF_KEY, currentIndex);
            //PlayerPrefs.Save();

            if (Panel != null)
            {
                Panel.SetActive(false);
            }
        }

        private void RemoveListeners()
        {
            SelectButton.onClick.RemoveAllListeners();
        }
    }
}