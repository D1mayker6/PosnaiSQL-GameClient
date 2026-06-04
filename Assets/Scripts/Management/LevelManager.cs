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

        [SerializeField] private SqlBricksManager _sqlBricksManagerPrefab;
        [SerializeField] private GameObject _constructorCanvasPrefab;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private PlayerResult _playerResult;
        private GameObject _constructorCanvas;

        private void Awake()
        {
            gameObject.transform.parent = null;
            DontDestroyOnLoad(gameObject);
            SetLevelSettings();
        }

        private void SetLevelSettings()
        {
            Application.targetFrameRate = 60;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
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
            if(_gameSessionData.CurrentOption.NameLocation == "Шёпот листвы")
                yield return SceneManager.LoadSceneAsync("Scenes/Forest");
            else
                yield return SceneManager.LoadSceneAsync("Scenes/Desert");


            var bricksManager = Instantiate(_sqlBricksManagerPrefab);
            bricksManager.OnAllBricksCollected += ShowConstructor;
        }

        private void ShowConstructor()
        {
            Debug.Log("Все блоки собраны! Запуск конструктора...");

            if (_constructorCanvas == null)
            {
                _constructorCanvas = Instantiate(_constructorCanvasPrefab);
                var constructorManager = _constructorCanvas.GetComponentInChildren<ConstructorManager>();
                
                // Передаём только runtime-данные
                constructorManager?.Initialize(_playerResult);
            }
            else
            {
                _constructorCanvas.SetActive(true);
            }
        }
    }
}