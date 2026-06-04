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

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private void Start()
        {
            _exitButton.onClick.AddListener(Exit);
        }

        public void Initialize(string condition)
        {
            _condition.text = condition;

            if (_gameSessionData == null)
            {
                Debug.LogError("GameSessionSO не назначен в InfoWindow!");
                return;
            }

            var option = _gameSessionData.CurrentOption;
            if (option == null)
            {
                Debug.LogError("CurrentOption не загружен!");
                return;
            }

            // Берём Base64 из опции
            if (string.IsNullOrEmpty(option.SchemaImage) || option.SchemaImage == "NULL")
            {
                Debug.LogWarning($"SchemaImage пуста для варианта {option.IdOption}");
                return;
            }

            var sprite = ImageLoader.LoadImageFromBase64(option.SchemaImage);
            if (sprite != null)
            {
                _schema.sprite = sprite;
            }
            else
            {
                Debug.LogWarning("Не удалось загрузить изображение из Base64");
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