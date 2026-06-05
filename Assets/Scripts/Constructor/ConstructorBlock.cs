using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Constructor
{
    public class ConstructorBlock : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        private RectTransform _rectTransform;
        private RectTransform _parentRectTransform;
        private Camera _canvasCamera;

        [SerializeField] private string _sqlOperator;
        [SerializeField] private bool _textCollected;

        [SerializeField] private TextMeshProUGUI _text;

        private Vector2 _pointerOffset;

        private void Start()
        {
            _rectTransform = GetComponent<RectTransform>();
            _parentRectTransform = _rectTransform.parent as RectTransform;
            var canvas = GetComponentInParent<Canvas>();

            if (canvas != null)
            {
                _canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay 
                    ? null 
                    : canvas.worldCamera;
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_parentRectTransform != null)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _parentRectTransform,
                    eventData.position,
                    _canvasCamera,
                    out Vector2 pointerPos
                );
                _pointerOffset = pointerPos - _rectTransform.anchoredPosition;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_parentRectTransform == null)
                return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _parentRectTransform,
                    eventData.position,
                    _canvasCamera,
                    out Vector2 localPoint))
            {
                var newPos = localPoint - _pointerOffset;
        
                var parentRect = _parentRectTransform.rect;
                var blockSize = _rectTransform.rect.size;
        
                var halfWidth = blockSize.x * _rectTransform.pivot.x;
                var halfHeight = blockSize.y * _rectTransform.pivot.y;
        
                newPos.x = Mathf.Clamp(newPos.x, parentRect.xMin + halfWidth, parentRect.xMax - halfWidth);
                newPos.y = Mathf.Clamp(newPos.y, parentRect.yMin + halfHeight, parentRect.yMax - halfHeight);
        
                _rectTransform.anchoredPosition = newPos;
            }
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
            _text = GetComponentInChildren<TextMeshProUGUI>();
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