using SideKicks.Scripts.Customization.Models;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class RoomItem : Icon
    {
        public TextMeshProUGUI NameText;
        public Image RoomBg, RoomIcon;
        public Button Button;
        public Button AddMoreButton;
        public bool IsSelected = false;

        private RoomShort _data => data as RoomShort;
        private RoomSelection _roomSelection;
        public override void Refresh()
        {

            AddMoreButton.gameObject.SetActive(_data.roomName.Equals("null"));
            _roomSelection = (RoomSelection)ClassReference;

            ResetSelection();

            NameText.text = _data.roomName.Equals("null") ? "" : _data.roomName;
            IsSelected = _data.isSelected;
            //if (IsSelected)
            //{
            //    RoomBg.color = Color.blue;
            //}
            SetImageIcon();
            AddListeners();
        }

        private void SetImageIcon()
        {
            string path = Path.Combine(Application.persistentDataPath, GameConstants.ROOM_ICON_PATH + _data.roomName + ".png");
            if (File.Exists(path))
            {
                byte[] data = File.ReadAllBytes(path);

                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(data);

                Sprite sprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f)
                );
                RoomIcon.sprite = sprite;
            }

            
        }

        private void AddListeners()
        {
            Button.onClick.RemoveAllListeners();
            AddMoreButton.onClick.RemoveAllListeners();

            Button.onClick.AddListener(OnClick);
            AddMoreButton.onClick.AddListener(OnAddMoreButton);
        }

        private void OnClick()
        {
            RoomManager.Instance.UpdateSelectedRoom(_data.roomName);
            //ResetSelection();
            //IsSelected = true;
            //RoomBg.color = Color.blue;
        }

        private void ResetSelection()
        {
            foreach (var room in _roomSelection.AvailableRooms.gameObject.GetComponentsInChildren<RoomItem>())
            {
                room.IsSelected = false;
                room.RoomBg.color = Color.white;
            }
            
        }

        private void OnAddMoreButton()
        {
            _roomSelection.Panel.SetActive(false);
            RoomManager.Instance.InitializeUI(true);
        }
    }
}