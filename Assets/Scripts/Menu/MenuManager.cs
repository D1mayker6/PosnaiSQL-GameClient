using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Management;
using Newtonsoft.Json;
using StatisticManagement;
using ui;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private Image _logo;
        [SerializeField] private Text _anyKeyText;

        [SerializeField] private InputField _nameInput;
        [SerializeField] private InputField _groupInput;
        [SerializeField] private InputField _optionInput;

        [SerializeField] private Button _enterDataButton;
        [SerializeField] private Button _playButton;

        [SerializeField] private LevelManager _levelManagerPrefab;

        [Header("Runtime Data")]
        [SerializeField] private GameSessionSO _gameSessionData;

        private bool _isActive;
        private string _name;
        private string _group;
        private int _idOption;

        private void Start()
        {
            _gameSessionData.Clear();
            
            _enterDataButton.gameObject.SetActive(false);
            _enterDataButton.onClick.AddListener(EnterData);
        }

        private void Update()
        {
            if (Input.anyKeyDown && !_isActive)
            {
                Destroy(_logo.gameObject);
                Destroy(_anyKeyText.gameObject);
                ActivateInputs();
                _isActive = true;
            }
        }

        private void ActivateInputs()
        {
            _nameInput.gameObject.SetActive(true);
            _groupInput.gameObject.SetActive(true);
            _enterDataButton.gameObject.SetActive(true);
        }

        private void EnterData()
        {
            if (!ValidateData())
                return;

            _name = _nameInput.text.Trim();
            _group = _groupInput.text.Trim();

            _nameInput.gameObject.SetActive(false);
            _groupInput.gameObject.SetActive(false);
            _enterDataButton.onClick.RemoveListener(EnterData);
            _enterDataButton.gameObject.SetActive(false);

            _optionInput.gameObject.SetActive(true);
            _playButton.gameObject.SetActive(true);
            _playButton.onClick.AddListener(Play);
        }

        private void Play()
        {
            if (!int.TryParse(_optionInput.text, out _idOption))
            {
                PopupFactory.Create("Ошибка!", "Введите номер варианта!", Color.crimson);
                return;
            }

            CheckOption();
        }

        private void CheckOption()
        {
            string optionDataPath = Path.Combine(Application.dataPath, "..", "OptionData");

            if (!Directory.Exists(optionDataPath))
            {
                Directory.CreateDirectory(optionDataPath);
                PopupFactory.Create("Ошибка!",
                    "Файлы с вариантами не найдены, обратитесь к преподавателю!",
                    Color.crimson);
                return;
            }

            string[] files = Directory.GetFiles(optionDataPath, "Export_Option_*.json");

            if (files.Length == 0)
            {
                PopupFactory.Create("Ошибка!",
                    "Файлы с вариантами не найдены, обратитесь к преподавателю!",
                    Color.crimson);
                return;
            }

            string latest = files.OrderByDescending(f => f).First();
            string json = File.ReadAllText(latest);

            OptionExportData data;
            try
            {
                data = JsonConvert.DeserializeObject<OptionExportData>(json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Ошибка парсинга JSON: {ex}");
                PopupFactory.Create("Ошибка!", "Файл вариантов поврежден!", Color.crimson);
                return;
            }

            var options = data?.Options ?? new List<ShowOption>();
            var option = options.FirstOrDefault(o => o.IdOption == _idOption);

            if (option == null)
            {
                PopupFactory.Create("Ошибка!", $"Вариант №{_idOption} не найден!", Color.crimson);
                return;
            }

            Debug.Log($"Вариант №{_idOption} найден! GoogleSheet: {data.GoogleSheet}");

            _gameSessionData.Setup(data.GoogleSheet, options, option);

            _playButton.onClick.RemoveListener(Play);
            StartOption(option);
        }

        private void StartOption(ShowOption option)
        {
            var manager = Instantiate(_levelManagerPrefab);

            var stat = new PlayerResult
            {
                Name = _name,
                Group = _group,
                IdOption = _idOption
            };

            manager.InitializeManager(stat);
        }

        private bool ValidateData()
        {
            string name = _nameInput.text;
            string group = _groupInput.text;

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(group))
                return true;

            PopupFactory.Create("Ошибка!", "Заполните все поля!", Color.crimson);
            return false;
        }
    }
}