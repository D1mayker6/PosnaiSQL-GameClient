using System;
using Management;
using StatisticManagement;
using ui;
using UnityEngine;
using UnityEngine.Events;

namespace Constructor
{
    public class QueryDetector : MonoBehaviour
    {
        [SerializeField] private RectTransform _constructorPanel;
        private RectTransform _detectorPoint;

        [SerializeField] private float _speed;
        [SerializeField] private float _verticalMove;
        [SerializeField] private float _raycastDistance = 50f; 
        [SerializeField] private string _sumQuery;
        [SerializeField] private StatisticSender _sender;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private Vector2 _startPos;
        private PlayerResult _playerResult;
        private TimerConstructor _timerConstructor;
        private UnityAction _action;

        private void Awake()
        {
            _detectorPoint = GetComponent<RectTransform>();
        }

        public void Initialize(PlayerResult playerResult, TimerConstructor timerConstructor, UnityAction action)
        {
            _playerResult = playerResult;
            _timerConstructor = timerConstructor;
            _action = action;
        }

        private void Start()
        {
            gameObject.SetActive(false);
            var rect = _constructorPanel.rect;
            _startPos = new Vector2(rect.xMin, rect.yMax);
            _detectorPoint.anchoredPosition = _startPos;
        }

        private void OnEnable()
        {
            _detectorPoint.anchoredPosition = _startPos;
        }

        private void Update()
        {
            _detectorPoint.anchoredPosition += Vector2.right * (_speed * Time.deltaTime);
            var rect = _constructorPanel.rect;
            var pointPos = _detectorPoint.anchoredPosition;

            if (pointPos.x > rect.xMax || pointPos.x < rect.xMin)
            {
                pointPos.x = rect.xMin;
                pointPos.y -= _verticalMove;
            }

            if (pointPos.y < rect.yMin)
            {
                gameObject.SetActive(false);
                var finish = CheckCorrectionQuery();
                _sumQuery = String.Empty;

                if (finish)
                {
                    _playerResult.IsPassed = true;
                    _playerResult.TimeGame = _timerConstructor.GetElapsedTime();
                    
                    PopupFactory.Create("Правильно!", "Запрос собран правильно!", Color.green, Application.Quit);
                    _sender.SendStatistic(_playerResult);
                }
                else
                {
                    _playerResult.IsPassed = false;
                    _playerResult.AttemptsCount++;
                    
                    PopupFactory.Create("Неправильно!", "Запрос собран неправильно!", Color.red, _action);
                }
            }

            _detectorPoint.anchoredPosition = pointPos;

            CheckBlocksWithRaycast();
        }

        private void CheckBlocksWithRaycast()
        {
            // Луч идёт ВНИЗ от текущей позиции детектора
            Vector2 rayOrigin = _detectorPoint.position;
            Vector2 rayDirection = Vector2.down;
    
            // Длина луча = высота одной строки
            float rayLength = _verticalMove;

            RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, rayDirection, rayLength);

            foreach (var hit in hits)
            {
                if (hit.collider == null)
                    continue;

                var block = hit.collider.GetComponent<ConstructorBlock>();
                if (block != null && block.TryCollect(out string text))
                {
                    if (!_sumQuery.Contains(text))
                    {
                        _sumQuery += $"{text} ";
                        Debug.Log($"Собран блок: {text}");
                    }
                }
            }
        }
        private bool CheckCorrectionQuery()
        {
            if (_gameSessionData == null)
            {
                Debug.LogError("GameSessionSO не назначен в QueryDetector!");
                return false;
            }

            var correctQuery = string.Join(" ", _gameSessionData.SqlOperators);
            return string.Equals(_sumQuery.Trim(), correctQuery, StringComparison.Ordinal);
        }
        private void OnDrawGizmos()
        {
            if (_detectorPoint == null)
                return;

            Gizmos.color = Color.red;
            Vector2 rayOrigin = _detectorPoint.position;
            Vector2 rayEnd = rayOrigin + Vector2.down * _raycastDistance;
            Gizmos.DrawLine(rayOrigin, rayEnd);
        }
    }
}