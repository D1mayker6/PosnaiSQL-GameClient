using System;
using System.Collections.Generic;
using Constructor;
using StatisticManagement;
using ui;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Management
{
    public class ConstructorManager : MonoBehaviour
    {
        [SerializeField] private List<ConstructorBlock> _constructorBlocks;
        [SerializeField] private ConstructorBlock _constructorBlockPrefab;

        [SerializeField] private GameObject _parentObject;
        
        [SerializeField] private RectTransform _constructorPanel;
        [SerializeField] private Button _confirmButton;

        [SerializeField] private GameObject _pointDetector;
        
        private ShowOption _option;
        private Statistic _statistic;

        [SerializeField] private Button _infoButton;
        [SerializeField] private GameObject _infoWindowPrefab;

        [SerializeField] private TimerConstructor _timerConstructor;

        private bool _statusGame = true;
        
        private void BlockGenerator(List<string> operators)
        {
            foreach (var op in operators)
            {
                var constructorBlock = ConstructorBlock.Create(_constructorBlockPrefab, op, SetBlockPosition());
                _constructorBlocks.Add(constructorBlock);
                constructorBlock.transform.SetParent(_parentObject.transform);
            }
        }

        private Vector2 SetBlockPosition()
        {
            var rect = _constructorPanel.rect;
            var margin = 100f;
            var x = Random.Range(rect.xMin + margin, rect.xMax - margin);
            var y = Random.Range(rect.yMin + margin * 2, rect.yMax - margin);
            var localPos = new Vector2(x, y);
            return _constructorPanel.TransformPoint(localPos);
        }

        public void Initialize(ShowOption option, Statistic statistic)
        {
            _option = option;
            _statistic = statistic;
        }

        private void Start()
        {
            InfoButton();
            BlockGenerator(SqlQueryParser.SqlOperators);
            _confirmButton.onClick.AddListener(Confirm);
            _infoButton.onClick.AddListener(InfoButton);
            _timerConstructor.StartTimer(_option.TimeLimit);
        }

        private void Update()
        {
            if (!_timerConstructor.IsTick && _statusGame)
            {
                _statusGame = _timerConstructor.IsTick;
                PopupFactory.Create("Время истекло!","Запущена принудительная проверка", Color.brown);
                Lose();
            }
        }

        private void Confirm()
        {
            _pointDetector.SetActive(true);
            _pointDetector.GetComponent<QueryDetector>().Initialize(_statistic, Reset);
            ManageBlocks();
            _confirmButton.gameObject.SetActive(false);
        }
        
        private void Lose()
        {
            _pointDetector.SetActive(true);
            _pointDetector.GetComponent<QueryDetector>().Initialize(_statistic, Application.Quit);
            ManageBlocks();
            _confirmButton.gameObject.SetActive(false);
            Debug.Log("beeee");
        }

        private void ManageBlocks()
        {
            foreach (var block in _constructorBlocks)
                block.enabled = !block.enabled;
        }

        private void InfoButton()
        {
            var obj = Instantiate(_infoWindowPrefab);
            obj.GetComponent<InfoWindow>().Initialize(_option.DecryptedCondition, _option.NameDatabase);
        }
        
        public void Reset()
        {
            ManageBlocks();
            foreach (var block in _constructorBlocks)
                block.TextCollected();
            _confirmButton.gameObject.SetActive(true);
        }
    }
}