using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ui
{
    public class Popup:MonoBehaviour
    {
        [SerializeField] private Text _text;
        [SerializeField] private Text _title;
        [SerializeField] private Button _okbutton;

        private void Start()
        {
            _okbutton.onClick.AddListener(OkButton);
        }

        public void Initialize(string title, string text)
        {
            _title.text = title;
            _text.text = text;
        }

        public void Initialize(string title, string text, Color color)
        {
            _title.text = title;
            _text.text = text;
            _title.color = color;
        }

        public void Initialize(string title, string text, Color color, UnityAction callback)
        {
            _title.text = title;
            _text.text = text;
            _title.color = color;
            _okbutton.onClick.AddListener(callback);
        }

        private void OkButton()
        {
            _okbutton.onClick.RemoveListener(OkButton);
            Destroy(gameObject);
        }
    }
}