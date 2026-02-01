using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Constructor
{
    public class ConstructorBlock : MonoBehaviour, IDragHandler
    {
    
        private RectTransform _rectTransform;
        
        [SerializeField] private string _sqlOperator;

        [SerializeField] private bool _textCollected;

        private Text _text;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnDrag(PointerEventData eventData)
        {
            _rectTransform.anchoredPosition += eventData.delta;
        }
        
        public static ConstructorBlock Create(ConstructorBlock prefab, string sqlOperator, Vector2 position)
        {
            var block = Instantiate(prefab, position, Quaternion.identity);
            block.Initialize(sqlOperator);
            return block;
        }

        private void Initialize(string sqlOperator)
        {
            _sqlOperator = sqlOperator;
            _text = GetComponentInChildren<Text>();
            _text.text = _sqlOperator;
        }

        public bool TryCollect(out string collectedText)
        {
            if (_textCollected)
            {
                collectedText = null;
                return false;
            }

            _textCollected = true;
            collectedText = _sqlOperator;
            return true;
        }

        public void TextCollected()
        {
            _textCollected = !_textCollected;
        }
    }
}
