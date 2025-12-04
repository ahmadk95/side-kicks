using UnityEngine;

namespace SideKicks.Scripts.Customization.UI
{
    public class CustomizationView : MonoBehaviour
    {
        private Customization _controller;

        private void Start()
        {
            _controller = new Customization(this);
        }
    }
}