using UnityEngine;
using UnityEngine.UI;

namespace SideKicks.Scripts.Customization.UI
{
    public class CustomizationView : MonoBehaviour
    {
        private Customization _controller;

        public Button EditBtn, SaveBtn, ExitBtn;
        public GameObject TypesViewPanel, SelectedItemPanel;
        public List FurnitureTypes;



        private void OnEnable()
        {
            if (_controller == null)
            {
                _controller = new Customization(this);
            }
        }
    }
}