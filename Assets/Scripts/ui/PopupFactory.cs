using UnityEngine;
using UnityEngine.Events;

namespace ui
{
    public class PopupFactory
    {
        public static GameObject Create(string title, string text)
        {
            var prefab = Resources.Load<GameObject>("UI/PopupPrefab");
            var instance = Object.Instantiate(prefab);

            var popup = instance.GetComponent<Popup>();
            popup.Initialize(title, text);
            return instance;
        }
        
        public static GameObject Create(string title, string text, Color color)
        {
            var prefab = Resources.Load<GameObject>("UI/PopupPrefab");
            var instance = Object.Instantiate(prefab);

            var popup = instance.GetComponent<Popup>();
            popup.Initialize(title, text, color);
            return instance;
        }
        public static GameObject Create(string title, string text, Color color, UnityAction action)
        {
            var prefab = Resources.Load<GameObject>("UI/PopupPrefab");
            var instance = Object.Instantiate(prefab);

            var popup = instance.GetComponent<Popup>();
            popup.Initialize(title, text, color, action);
            return instance;
        }
    }
}