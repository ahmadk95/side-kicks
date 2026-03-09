using SideKicks.Scripts.Customization.Models;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class FurnitureIcon : Icon
    {
        public Image ItemImage;
        public Button Button;
        public Color SelectedColor;

        public bool IsSelected = false;

        private FurnitureShort _data => data as FurnitureShort;
        private CustomizationView _customizationView;

        public override void Refresh()
        {
            ItemImage.sprite = _data.sprite;
            _customizationView = (CustomizationView)ClassReference;
            IsSelected = RoomManager.Instance.RoomObjects.ContainsKey(_data.type);

            if (IsSelected)
            {
                ShowSelectedVFX();
            }
            ResetSelection();
            AddListeners();
        }

        private void AddListeners()
        {
            Button.onClick.RemoveAllListeners();
            Button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            ResetSelection();
            //if (IsSelected) return;
            IsSelected = true;
            ShowSelectedVFX();
            UpdateFurniture();
        }

        private void UpdateFurniture()
        {
            GameObject obj = Resources.Load<GameObject>($"{GameConstants.FURNITURE_PREFAB_PATH}{_data.type}/{_data.sprite.name}");
            //RoomManager.Instance.AddOldObject(_data.type);
            //RoomManager.Instance.AddNewObject(obj, _data.type);
        }

        private void ResetSelection()
        {
            foreach (var item in _customizationView.FurnitureItem.gameObject.GetComponentsInChildren<FurnitureIcon>())
            {
                item.IsSelected = false;
                item.ItemImage.color = Color.white;
            }
        }

        private void ShowSelectedVFX()
        {
            ItemImage.color = SelectedColor;
        }
    }
}