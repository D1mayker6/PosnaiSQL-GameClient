using System;
using Management;
using StatisticManagement;
using UnityEngine;

namespace LevelObjects
{
    public class ConstructorObject : MonoBehaviour
    {
        private bool _onTriggered;

        [SerializeField] private Canvas _constructorPrefab;
    
        private GameObject _player;
        
        private ShowOption _option;
        
        private Statistic _statistic;

        private TimerLevel _timerLevel;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                _onTriggered = true;
                _player = other.gameObject;
            }
        }

        public void Initialize(ShowOption option, Statistic statistic, TimerLevel timerLevel)
        {
            _option = option;
            _statistic = statistic;
            _timerLevel = timerLevel;
        }

        private void Update()
        {
            if (!_onTriggered)
                return;
            if (Input.GetKeyDown(KeyCode.E))
            {
                _statistic.TimeGame += TimerLevel.OnConstructorEnabled.Invoke();
                var obj = Instantiate(_constructorPrefab, transform.position, Quaternion.identity);
                obj.GetComponent<ConstructorManager>().Initialize(_option, _statistic);
                _player.gameObject.SetActive(false);
                gameObject.SetActive(false);
            }
        }
    }
}
