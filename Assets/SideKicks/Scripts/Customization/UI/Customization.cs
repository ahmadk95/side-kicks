using SideKicks.Scripts.Customization.Models;

namespace SideKicks.Scripts.Customization.UI
{
    public class Customization
    {
        private CustomizationView _view;

        private Room CurrentRoom => RoomManager.Instance.CurrentRoom;

        public Customization(CustomizationView view)
        {
            _view = view;
        }

        private void Initialize()
        {
            
        }
        
        private void AddListeners()
        {
            
        }
        
        private void RemoveListeners()
        {
            
        }
        
    }
}