using System;
using Management;
using UnityEngine;
using UnityEngine.UI;

namespace Constructor
{
    public class EndPopup : MonoBehaviour
    {
        [SerializeField] private Text _title;
        [SerializeField] private Button _okbutton;
        [SerializeField] private ConstructorManager _constructor;

        private void Awake()
        {
            _okbutton.onClick.RemoveAllListeners();
        }

        private void Start()
        {
            _constructor = FindAnyObjectByType<ConstructorManager>();
        }

        public void StartNotification(bool win)
        {
            switch (win)
            {
                case true:
                    _title.color = Color.green;
                    _title.text = "Победа!";
                    _okbutton.onClick.AddListener(ExitGame);
                    break;
                case false:
                    _title.color = Color.red;
                    _title.text = "Поражение!";
                    _okbutton.onClick.AddListener(ClosePopup);
                    break;
            }
        }

        private void ExitGame()
        {
            Destroy(gameObject);
            Application.Quit();
        }

        private void ClosePopup()
        {
            Destroy(gameObject);
            _constructor.Reset();
        }

        private void OnDestroy()
        {
            _okbutton.onClick.RemoveAllListeners();
        }
    }
}
