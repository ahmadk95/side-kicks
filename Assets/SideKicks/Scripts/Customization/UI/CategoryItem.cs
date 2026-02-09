using SideKicks.Scripts.Customization.Models;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class CategoryItem : Icon
    {
        public TextMeshProUGUI NameText;
        public Button Button;

        private string _data => data as string;
        private CustomizationView _customizationView;

        public override void Refresh()
        {
            _customizationView = (CustomizationView)ClassReference;

            NameText.text = _data;
            AddListeners();
        }

        private void Start()
        {
            AddListeners();
        }

        private void AddListeners()
        {
            Button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            List<FurnitureShort> furnitureItems = new();
            var items = Resources.LoadAll<Sprite>(GameConstants.FURNITURE_ICON_PATH + _data).ToList();

            RoomManager.Instance.TryGetFurnitureType(_data, out FurnitureType type);

            foreach (var item in items)
            {
                furnitureItems.Add(new(item, type));
            }

            _customizationView.FurnitureItem.SetReference(_customizationView);
            _customizationView.FurnitureItem.Items = furnitureItems as IEnumerable;
            _customizationView.SelectedItemPanel.SetActive(true);
            _customizationView.CategoriesPanel.SetActive(false);
        }

    }
}