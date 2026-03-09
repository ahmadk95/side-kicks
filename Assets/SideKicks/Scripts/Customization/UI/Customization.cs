using Microsoft.IdentityModel.Tokens;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SideKicks.Scripts.Customization.UI
{
    public class Customization
    {
        private CustomizationView _view;

        private List<string> _furnitureCategories = new();

        public Customization(CustomizationView view)
        {
            _view = view;
        }

        public void Initialize()
        {
            ResetUI(false);
            InitializeCategories();
            RoomManager.Instance.OldObjects.Clear();
            RoomManager.Instance.NewObjects.Clear();
            AddListeners();
        }
        
        private void InitializeCategories()
        {
            RoomManager.Instance.FurnitureTypes.ForEach(item =>
            {
                _furnitureCategories.Add(item.ToString());
            });

            _view.FurnitureTypes.SetReference(_view);
            _view.FurnitureTypes.Items = _furnitureCategories as IEnumerable;
        }

        private void AddListeners()
        {
            _view.EditBtn.onClick.AddListener(OnEdit);
            _view.SaveBtn.onClick.AddListener(OnSave);
            _view.ExitBtn.onClick.AddListener(OnExit);
        }
        
        private void OnEdit()
        {
            UpdateButtonsState(true);
            _view.RoomNameParent.SetActive(true);
            _view.CategoriesPanel.SetActive(true);
        }

        private void OnSave()
        {
            if(_view.RoomName.text.ToString().IsNullOrEmpty())
            {
                Debug.LogError("Please set the room name");
                return;
            }
            RoomManager.Instance.AddRoom(_view.RoomName.text);
            RoomManager.Instance.CaptureRoom.Capture(_view.RoomName.text);
            string json = JsonUtility.ToJson(RoomManager.Instance.RoomLibrary);
            PlayerPrefs.SetString("rooms", json);
            PlayerPrefs.Save();

            foreach (var item in RoomManager.Instance.OldObjects.Values)
            {
                GameObject.Destroy(item);
            }
            RoomManager.Instance.OldObjects.Clear();
            RoomManager.Instance.NewObjects.Clear();
        }

        private void OnExit()
        {
            if (RoomManager.Instance.NewObjects.Count > 0)
            {
                foreach (var item in RoomManager.Instance.OldObjects.Values)
                {
                    item.SetActive(true);
                }

                foreach (var item in RoomManager.Instance.NewObjects.Values)
                {
                    GameObject.Destroy(item);
                }
                RoomManager.Instance.OldObjects.Clear();
                RoomManager.Instance.NewObjects.Clear();
            }


            ResetUI(false);
            _view.RoomCustomizationPanel.SetActive(false);
            _view.MainUIPanel.SetActive(true);

            //RoomManager.Instance.ClearRoom();

            RoomManager.Instance.CurrentRoom = RoomManager.Instance.RoomLibrary.rooms.Find(r => r.isSelected);
        }

        private void UpdateButtonsState(bool isEdit)
        {
            _view.EditBtn.gameObject.SetActive(!isEdit);
            _view.SaveBtn.gameObject.SetActive(isEdit);
            _view.ExitBtn.gameObject.SetActive(isEdit);
        }

        private void ResetUI(bool isEdit)
        {
            UpdateButtonsState(isEdit);
            _view.RoomName.text = string.Empty;
            _view.RoomNameParent.SetActive(false);
            _view.SelectedItemPanel.SetActive(false);
            _view.CategoriesPanel.SetActive(false);
            Dispose();
        }

        private void RemoveListeners()
        {
            _view.EditBtn.onClick.RemoveAllListeners();
            _view.SaveBtn.onClick.RemoveAllListeners();
            _view.ExitBtn.onClick.RemoveAllListeners();
        }
        
        public void Dispose()
        {
            RemoveListeners();
        }


    }
}