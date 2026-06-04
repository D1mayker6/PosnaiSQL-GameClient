using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DefaultNamespace;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace StatisticManagement
{
    public class StatisticSender : MonoBehaviour
    {
        [Header("Сессионные данные")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private string _webAppUrl;

        private void Awake()
        {
            LoadConfig();
        }

        private void LoadConfig()
        {
            string configPath = Path.Combine(Application.streamingAssetsPath, "gamebin.json");

            if (!File.Exists(configPath))
            {
                Debug.LogError($"Файл конфига не найден: {configPath}");
                return;
            }

            try
            {
                string json = File.ReadAllText(configPath);
                var config = JsonConvert.DeserializeObject<DatabinConfig>(json);
                _webAppUrl = config.WebAppUrl;
                Debug.Log($"WebAppUrl загружен: {_webAppUrl}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка чтения конфига: {ex.Message}");
            }
        }

        public async Task SendStatistic(PlayerResult playerResult)
        {
            if (string.IsNullOrWhiteSpace(_webAppUrl))
            {
                Debug.LogError("WebAppUrl не загружен! Проверьте databin.json в StreamingAssets.");
                return;
            }

            if (_gameSessionData == null)
            {
                Debug.LogError("GameSessionSO не назначен в StatisticSender!");
                return;
            }

            if (string.IsNullOrWhiteSpace(_gameSessionData.GoogleSheetUrl))
            {
                Debug.LogError("GoogleSheetUrl пустой!");
                return;
            }

            if (_gameSessionData.CurrentOption == null)
            {
                Debug.LogError("CurrentOption отсутствует!");
                return;
            }

            playerResult.IdOption = _gameSessionData.CurrentOption.IdOption;
            playerResult.TimeLimit = _gameSessionData.CurrentOption.TimeLimit;

            var requestData = new StatisticRequest
            {
                SpreadsheetUrl = _gameSessionData.GoogleSheetUrl,
                Result = playerResult
            };

            string json = JsonConvert.SerializeObject(requestData);
            Debug.Log($"Отправляем: {json}");

            using (var request = new UnityWebRequest(_webAppUrl, UnityWebRequest.kHttpVerbPOST))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var operation = request.SendWebRequest();
                while (!operation.isDone)
                    await Task.Yield();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log($"Статистика отправлена! Ответ: {request.downloadHandler.text}");
                }
                else
                {
                    Debug.LogError($"Ошибка: {request.error}");
                    Debug.LogError($"Ответ: {request.downloadHandler.text}");
                }
            }
        }
    }
}