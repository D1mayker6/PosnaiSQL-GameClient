using System;
using UnityEngine;
using UnityEngine.UI;

namespace Constructor
{
    public class InfoWindow : MonoBehaviour
    {
        [SerializeField] private Text _condition;
        [SerializeField] private Image _schema;
        [SerializeField] private Button _exitButton;

        private void Start()
        {
            _exitButton.onClick.AddListener(Exit);
        }

        public void Initialize(string condition, string nameDatabase)
        {
            _condition.text = condition;
            var sprite = new ImageLoader().LoadImage(nameDatabase);
            if (sprite != null)
            {
                _schema.sprite = sprite;
            }
        }

        private void Exit()
        {
            _exitButton.onClick.RemoveListener(Exit);
            Destroy(gameObject);
        }
        
        public void Scale()
        {
            if (_schema.rectTransform.localScale == Vector3.one * 2f)
            {
                _schema.rectTransform.localScale = Vector3.one;
                return;
            }
            _schema.rectTransform.localScale = Vector3.one * 2f;
        }
    }
}
