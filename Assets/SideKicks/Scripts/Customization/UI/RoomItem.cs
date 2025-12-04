using System;
using SideKicks.Scripts.Customization.Models;
using TMPro;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class RoomItem : Icon
    {
        public TextMeshProUGUI  NameText;
        public Image RoomBg;
        public Button Button;
        public Button AddMoreButton;

        private RoomShort _data => data as RoomShort;
        private RoomSelection _roomSelectionRef;
        public override void Refresh()
        {
            // AddMoreButton.gameObject.SetActive(_data.roomName.Equals("null"));
            
            AddListeners();
        }

        private void Start()
        {
            // AddMoreButton.gameObject.SetActive(_data.roomName.Equals("null"));
            
            AddListeners();
        }

        private void AddListeners()
        {
            Button.onClick.AddListener(OnClick);
            AddMoreButton.onClick.AddListener(OnAddMoreButton);
        }
        
        private void OnClick()
        {
            
        }

        private void OnAddMoreButton()
        {
            RoomManager.Instance.InitializeUI(true);
        }
    }
}