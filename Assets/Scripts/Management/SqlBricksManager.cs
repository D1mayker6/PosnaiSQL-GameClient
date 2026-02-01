using System.Collections.Generic;
using LevelObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Management
{
    public class SqlBricksManager : MonoBehaviour
    {
        [SerializeField] private List<SqlBrick> _sqlBricks;

        [SerializeField] private List<Transform> _spawnPoints;

        [SerializeField] private Player _player;
        [SerializeField] private SqlBrick _sqlBrickPrefab;
        [SerializeField] private GameObject _parentObject;
        
        public static int TotalCount;
    
        private void BricksGenerator(List<string> operators)
        {
            foreach (var op in operators)
            {
                var brick = SqlBrick.Create(_sqlBrickPrefab, op);
                brick.transform.SetParent(_parentObject.transform);
                brick.transform.position = SetPositionBlock();
                _sqlBricks.Add(brick);
            }
            TotalCount = _sqlBricks.Count;
        }

        private Vector3 SetPositionBlock()
        {
            if (_spawnPoints.Count == 0)
                SetupSpawnpointsList();
            
            var index = Random.Range(0, _spawnPoints.Count);
            var spawnpoint =  _spawnPoints[index].position;
            _spawnPoints.RemoveAt(index);
            return spawnpoint;
        }

        private void Awake()
        {
            _player = GameObject.FindWithTag("Player").GetComponent<Player>();
            _parentObject = new GameObject("Bricks");
            _parentObject.transform.SetParent(transform);
            SetupSpawnpointsList();
            BricksGenerator(SqlQueryParser.SqlOperators);
            
        }

        private void SetupSpawnpointsList()
        {
            var tempObjects = GameObject.FindGameObjectsWithTag("Spawnpoint");
            foreach (var tr in tempObjects)
                _spawnPoints.Add(tr.GetComponent<Transform>());
        }

        private void Start()
        {
            _player.SubscribeOnDied(Restart);
            LevelManager.Instance.OnDataLoaded?.Invoke();
        }

        private void Restart()
        {
            foreach (var brick in _sqlBricks)
            {
                brick.gameObject.SetActive(true);
                brick.transform.position = SetPositionBlock();
            }
        }
    }
}
