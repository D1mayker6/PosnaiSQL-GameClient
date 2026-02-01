using System;
using System.Collections;
using LevelObjects;
using StatisticManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Management
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;

        public System.Action OnDataLoaded;
        [SerializeField] private SqlQueryParser _sqlQueryParser;
        [SerializeField] private SqlBricksManager _sqlBricksManager;
        [SerializeField] private GameObject _constructorPrefab;
        private ShowOption _option;
        private Statistic _statistic;
        [SerializeField] private TimerLevel _timerLevel;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            gameObject.transform.parent = null;
            Instance = gameObject.GetComponent<LevelManager>();
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
        }

        public void InitializeManager(ShowOption option, Statistic statistic)
        {
            Debug.Log($"Запуск варианта # {option.IdOption}");
            _option = option;
            _statistic = statistic;
            StartCoroutine(InitializeLevel());
        }
        
        private IEnumerator InitializeLevel()
        {
            yield return SceneManager.LoadSceneAsync("Level1");
            var obj = new GameObject("SqlQueryParser");
            var parser = obj.AddComponent<SqlQueryParser>();
            Debug.Log(parser);
            parser.Initialize(_option);
            if (!parser.CheckOperators())
                yield return null;
            Instantiate(_sqlBricksManager);
        }

        public void SetupConstructor()
        {
            var spawn = GameObject.FindGameObjectWithTag("ConstructorObject").transform;
            var obj= Instantiate(_constructorPrefab, spawn.position, Quaternion.identity);
            obj.GetComponent<ConstructorObject>().Initialize(_option, _statistic, _timerLevel);
            Destroy(spawn.gameObject);
            Debug.Log("pepe");
        }
    }
}