using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class CustomizationView : MonoBehaviour
    {
        private Customization _controller;

        public TMP_InputField RoomName;
        public Button EditBtn, SaveBtn, ExitBtn;
        public GameObject CategoriesPanel, SelectedItemPanel, RoomNameParent;
        public List FurnitureTypes;
        public List FurnitureItem;

        public GameObject RoomCustomizationPanel, MainUIPanel;


        private void OnEnable()
        {
            if (_controller == null)
            {
                _controller = new Customization(this);
            }
            _controller.Initialize();
        }

        private void OnDisable()
        {
            
        }
    }
}