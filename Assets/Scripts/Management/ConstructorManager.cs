using System;
using System.Collections.Generic;
using Constructor;
using StatisticManagement;
using ui;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Management
{
    public class ConstructorManager : MonoBehaviour
    {
        [SerializeField] private List<ConstructorBlock> _constructorBlocks = new();
        [SerializeField] private ConstructorBlock _constructorBlockPrefab;

        [SerializeField] private GameObject _parentObject;
        [SerializeField] private RectTransform _constructorPanel;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private GameObject _pointDetector;

        [SerializeField] private Button _infoButton;
        [SerializeField] private GameObject _infoWindowPrefab;

        [SerializeField] private TimerConstructor _timerConstructor;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;
        
        [SerializeField] private ConstructorHelper _constructorHelperPrefab;

        private PlayerResult _playerResult;
        private bool _statusGame = true;

        public void Initialize(PlayerResult playerResult)
        {
            _playerResult = playerResult;
        }

        private void Start()
        {
            if (_gameSessionData == null)
            {
                Debug.LogError("GameSessionSO не назначен в инспекторе!");
                return;
            }

            SetConstructorSettings();
            Instantiate(_constructorHelperPrefab);
            InfoButton();
            BlockGenerator(_gameSessionData.SqlOperators);
            _confirmButton.onClick.AddListener(Confirm);
            _infoButton.onClick.AddListener(InfoButton);
            _timerConstructor.StartTimer(_gameSessionData.CurrentOption.TimeLimit);
        }

        private void SetConstructorSettings()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            // Проверяем только РЕАЛЬНЫЙ timeout, а не остановку таймера
            if (_timerConstructor.IsTimeout && _statusGame)
            {
                _statusGame = false;
                PopupFactory.Create("Время истекло!", "Запущена принудительная проверка", Color.brown);
                Lose();
            }
        }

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

        private void Confirm()
        {
            _timerConstructor.StopTimer();
            _pointDetector.SetActive(true);
            _pointDetector.GetComponent<QueryDetector>().Initialize(_playerResult, _timerConstructor, OnCheckComplete);
            ManageBlocks();
            _confirmButton.gameObject.SetActive(false);
        }

        private void Lose()
        {
            _timerConstructor.StopTimer();
            _pointDetector.SetActive(true);
            _pointDetector.GetComponent<QueryDetector>().Initialize(_playerResult, _timerConstructor, Application.Quit);
            ManageBlocks();
            _confirmButton.gameObject.SetActive(false);
        }

        private void ManageBlocks()
        {
            foreach (var block in _constructorBlocks)
                block.enabled = !block.enabled;
        }

        private void InfoButton()
        {
            var obj = Instantiate(_infoWindowPrefab);
            obj.GetComponent<InfoWindow>().Initialize(_gameSessionData.CurrentOption.Condition);
        }

        private void OnCheckComplete()
        {
            _timerConstructor.ResumeTimer();
            ManageBlocks();
            foreach (var block in _constructorBlocks)
                block.TextCollected();
            _confirmButton.gameObject.SetActive(true);
        }
    }
}