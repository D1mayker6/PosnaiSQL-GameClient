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

        [SerializeField] private string _sumQuery;
        
        [SerializeField] private EndPopup _notification;

        private Vector2 _startPos;

        private Statistic _statistic;
        
        private UnityAction _action;
        
        

        private void Awake()
        {
            _detectorPoint = GetComponent<RectTransform>();
        }

        public void Initialize(Statistic statistic, UnityAction action)
        {
            _statistic = statistic;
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
                var finish= CheckCorrectionQuery();
                _sumQuery = String.Empty;
                if (finish)
                {
                    PopupFactory.Create("Правильно!", "Запрос собран правильно!", Color.forestGreen, Application.Quit);
                    var lvl = Convert.ToInt32(_statistic.TimeGame);
                    _statistic.TimeGame = String.Empty;
                    var cons = TimerConstructor.OnFinished.Invoke();
                    var time = lvl + cons;
                    _statistic.TimeGame = $"{(time / 60):D2}:{(time % 60):D2}";
                    StatisticSender.SendStatistic(_statistic);                                                                             
                }
                else
                {
                    _statistic.AttemptsCount++;
                    PopupFactory.Create("Неправильно!", "Запрос собран не правильно!", Color.brown, _action);
                }
            }
        
            _detectorPoint.anchoredPosition = pointPos;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            var block = other.GetComponent<ConstructorBlock>();
            if (block != null && block.TryCollect(out string text))
            {
                _sumQuery += $"{text} ";
            }
        }

        private bool CheckCorrectionQuery()
        {
            var correctQuery = string.Join(" ", SqlQueryParser.SqlOperators);
            if (string.Equals(_sumQuery.Trim(), correctQuery))
                return true;
        
            return false;
        }
    }
}
