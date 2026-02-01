using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Management;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
        [SerializeField] private InputField _surnameInput;
        [SerializeField] private InputField _groupInput;
        [SerializeField] private InputField _optionInput;
        
        [SerializeField] private Button _enterDataButton;
        [SerializeField] private Button _playButton;
        
        [SerializeField] private LevelManager _levelManagerPrefab;
        
        
        private bool _isActive;
        private string _name;
        private string _surname;
        private string _group;
        private int _idOption;

        private void Start()
        {
            _enterDataButton.gameObject.SetActive(true);
            _enterDataButton.onClick.AddListener(EnterData);
            _enterDataButton.gameObject.SetActive(false);
        }

        void Update()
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
            _surnameInput.gameObject.SetActive(true);
            _groupInput.gameObject.SetActive(true);
            _enterDataButton.gameObject.SetActive(true);
        }

        private void EnterData()
        {
            if (!ValidateData())
                return;
            
            _name = _nameInput.text;
            _surname = _surnameInput.text;
            _group = _groupInput.text;
            _nameInput.gameObject.SetActive(false);
            _surnameInput.gameObject.SetActive(false);
            _groupInput.gameObject.SetActive(false);
            _enterDataButton.onClick.RemoveListener(EnterData);
            _enterDataButton.gameObject.SetActive(false);
            _optionInput.gameObject.SetActive(true);
            _playButton.gameObject.SetActive(true);
            _playButton.onClick.AddListener(Play);
        }

        private void Play()
        {
                _idOption = int.Parse(_optionInput.text);
                CheckOption();
            try
            {
            }
            catch
            {
                PopupFactory.Create("Ошибка!", "Введите валидные данные!", Color.crimson);
            }



        }

        private void CheckOption()
        {
            var gamebinPath = File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "gamebin.json"));
            var obj = JObject.Parse(gamebinPath);

            string path = obj["OptionsPath"]!.ToString();

            string[] files = Directory.GetFiles(path, "Options_*.json");
            if (files.Length > 0)
            {
                string latest = files.OrderByDescending(f => f).First();
                string json = File.ReadAllText(latest);
                var options = JsonConvert.DeserializeObject<List<ShowOption>>(json);
                var option = options.FirstOrDefault(o => o.IdOption == _idOption);
                if (option == null)
                    PopupFactory.Create("Ошибка!", "Вариант не найден!", Color.crimson);
                Debug.Log($"Вариант № {_idOption} найден!");
                _playButton.onClick.RemoveListener(Play);
                StartOption(option);
            }
        }

        private void StartOption(ShowOption option)
        {
            var manager = Instantiate(_levelManagerPrefab);
            var stat = new Statistic();
            stat.Name = _name;
            stat.Surname = _surname;
            stat.Group = _group;
            stat.IdOption = _idOption;
            manager.InitializeManager(option, stat);
          }
        
        private bool ValidateData()
        { 
            var name =  _nameInput.text;
            var surname = _surnameInput.text;
            var group = _groupInput.text;
            if (name != String.Empty && surname != String.Empty && group != String.Empty)
                return true;
            PopupFactory.Create("Ошибка!", "Заполните все поля!", Color.crimson);
            return false;
        }


    }
}
