using System.Collections;
using LevelObjects;
using StatisticManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Management
{
    public class LevelManager : MonoBehaviour
    {
        public System.Action OnDataLoaded;

        [SerializeField] private SqlBricksManager _sqlBricksManagerForestPrefab;
        [SerializeField] private SqlBricksManager _sqlBricksManagerDesertPrefab;
        [SerializeField] private GameObject _constructorCanvasPrefab;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private PlayerResult _playerResult;
        private GameObject _constructorCanvas;

        private void Awake()
        {
            gameObject.transform.parent = null;
            DontDestroyOnLoad(gameObject);
        }



        public void InitializeManager(PlayerResult playerResult)
        {
            var option = _gameSessionData.CurrentOption;
            Debug.Log($"Запуск варианта #{option.IdOption}");

            _playerResult = playerResult;

            var operators = SqlQueryParser.Parse(option.QueryString);

            if (operators.Count == 0)
            {
                Debug.LogError("SQL-запрос пустой или не удалось распарсить!");
                return;
            }

            _gameSessionData.SetSqlOperators(operators);
            Debug.Log($"Распарсено {operators.Count} операторов");

            StartCoroutine(InitializeLevel());
        }

        private IEnumerator InitializeLevel()
        {
            if (_gameSessionData.CurrentOption.NameLocation == "Шёпот листвы")
            {
                yield return SceneManager.LoadSceneAsync("Scenes/Forest");
                var bricksManager = Instantiate(_sqlBricksManagerForestPrefab);
                bricksManager.OnAllBricksCollected += ShowConstructor;
            }
            else if (_gameSessionData.CurrentOption.NameLocation == "Знойная пустыня")
            {
                yield return SceneManager.LoadSceneAsync("Scenes/Desert");
                var bricksManager = Instantiate(_sqlBricksManagerDesertPrefab,new Vector3(-28f,17.3f,0),Quaternion.identity);
                bricksManager.OnAllBricksCollected += ShowConstructor;
            }


        }

        private void ShowConstructor()
        {
            Debug.Log("Все блоки собраны! Запуск конструктора...");

            if (_constructorCanvas == null)
            {
                _constructorCanvas = Instantiate(_constructorCanvasPrefab);
                var constructorManager = _constructorCanvas.GetComponentInChildren<ConstructorManager>();
                
                constructorManager?.Initialize(_playerResult);
            }
            else
            {
                _constructorCanvas.SetActive(true);
            }
        }
    }
}