using System;
using System.Collections.Generic;
using LevelObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Management
{
    public class SqlBricksManager : MonoBehaviour
    {
        [SerializeField] private SqlBrick _sqlBrickPrefab;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private List<SqlBrick> _sqlBricks = new();
        private List<Transform> _spawnPoints = new();
        private GameObject _parentObject;
        private Player _player;

        private int _collectedCount = 0;

        public int TotalCount => _sqlBricks.Count;
        public event Action OnAllBricksCollected;

        private void Awake()
        {
            _player = GameObject.FindWithTag("Player").GetComponent<Player>();
            _parentObject = new GameObject("Bricks");
            _parentObject.transform.SetParent(transform);

            SetupSpawnpointsList();

            var operators = _gameSessionData.SqlOperators;

            if (operators == null || operators.Count == 0)
            {
                Debug.LogError("Операторы не загружены в GameSessionSO!");
                return;
            }

            BricksGenerator(operators);
        }

        private void Start()
        {
            _player.SubscribeOnDied(Restart);

            var levelManager = FindObjectOfType<LevelManager>();
            levelManager?.OnDataLoaded?.Invoke();
        }

        private void BricksGenerator(List<string> operators)
        {
            foreach (var op in operators)
            {
                var brick = SqlBrick.Create(_sqlBrickPrefab, op);
                brick.transform.SetParent(_parentObject.transform);
                brick.transform.position = SetPositionBlock();
                _sqlBricks.Add(brick);
            }
        }

        private Vector3 SetPositionBlock()
        {
            if (_spawnPoints.Count == 0)
                SetupSpawnpointsList();

            var index = Random.Range(0, _spawnPoints.Count);
            var spawnpoint = _spawnPoints[index].position;
            _spawnPoints.RemoveAt(index);
            return spawnpoint;
        }

        private void SetupSpawnpointsList()
        {
            var tempObjects = GameObject.FindGameObjectsWithTag("Spawnpoint");
            foreach (var tr in tempObjects)
                _spawnPoints.Add(tr.GetComponent<Transform>());
        }

        public void OnBrickCollected()
        {
            _collectedCount++;
            if (_collectedCount >= TotalCount)
            {
                OnAllBricksCollected?.Invoke();
            }
        }

        private void Restart()
        {
            _collectedCount = 0;
            
            foreach (var brick in _sqlBricks)
            {
                brick.gameObject.SetActive(true);
                brick.transform.position = SetPositionBlock();
            }
        }
    }
}