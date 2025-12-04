using System;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class FurnitureItem : Icon
    {
        public Image Icon;
        public Button Button;
        public Color SelectedColor;

        private bool _isSelected = false;

        public override void Refresh()
        {
            
        }

        private void Start()
        {
            AddListeners();
        }

        private void AddListeners()
        {
            Button.onClick.AddListener(OnClick);
        }

        public void SetIcon(FurnitureType type)
        {
            
        }
        
        private void OnClick()
        {
            if (_isSelected) return;
            
            ShowSelectedVFX();
            RoomManager.Instance.Bed1.SetActive(false);
            RoomManager.Instance.Bed2.SetActive(true);
            RoomManager.Instance.ItemPanel.SetActive(false);
        }

        private void ShowSelectedVFX()
        {
            Icon.color = SelectedColor;
        }
    }
}