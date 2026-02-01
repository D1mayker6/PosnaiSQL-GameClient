using System;
using UnityEngine;
using UnityEngine.UI;

namespace Management
{
    public class TimerLevel : MonoBehaviour
    {
        [SerializeField] private float _timer = 0f;
        public float Timer
        {
            get => _timer;
            private set => _timer = value;
        }

        private int _lastSecond = -1;
        private Text _timerText;
        
        public static Func<int> OnConstructorEnabled;

        private void Start()
        {
            _timerText = GetComponent<Text>();
            OnConstructorEnabled = () => Mathf.FloorToInt(_timer);
        }

        void Update()
        {
            Timer += Time.deltaTime;
            var currentSecond = Mathf.FloorToInt(Timer);
            if (currentSecond != _lastSecond)
            {
                _lastSecond = currentSecond;
                var min = currentSecond / 60;
                var sec = currentSecond % 60;
                _timerText.text = $"{min:D2}:{sec:D2}";
            }

                                     



        }
    }
}
